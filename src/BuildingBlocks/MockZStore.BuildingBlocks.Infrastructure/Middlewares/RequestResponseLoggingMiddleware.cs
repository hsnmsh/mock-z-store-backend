using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using MockZStore.BuildingBlocks.Abstractions.CustomAttributes;
using MockZStore.BuildingBlocks.Abstractions.Exceptions;
using MockZStore.BuildingBlocks.Abstractions.Models;
using System.Text;
using System.Text.Json;

namespace MockZStore.BuildingBlocks.Infrastructure.Middlewares;

public sealed class RequestResponseLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true };

    public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var endpoint = context.GetEndpoint();

        // Check for attribute to skip logging
        var skipMiddleware = endpoint?.Metadata.GetMetadata<IgnoreRequestResponseLoggingMiddlewareAttribute>();

        if (skipMiddleware != null) 
        {
            await _next(context);

            return;
        }

        // Log request details
        try
        {
            context.Request.EnableBuffering();
        }
        catch
        {
            // ignore if buffering cannot be enabled
        }

        var request = context.Request;
        var reqBuilder = new StringBuilder();
        reqBuilder.AppendLine("Incoming HTTP request:");
        reqBuilder.AppendLine($"{request.Method} {request.Scheme}://{request.Host}{request.Path}{request.QueryString}");

        reqBuilder.AppendLine("Headers:");
        foreach (var h in request.Headers)
        {
            reqBuilder.AppendLine($"  {h.Key}: {string.Join(", ", h.Value.ToArray())}");
        }

        if (request.QueryString.HasValue)
        {
            reqBuilder.AppendLine($"QueryString: {request.QueryString}");
        }

        if (request.RouteValues?.Count > 0)
        {
            reqBuilder.AppendLine("RouteValues:");

            foreach (var kvp in request.RouteValues)
            {
                reqBuilder.AppendLine($"  {kvp.Key}: {kvp.Value}");
            }
        }

        string requestBody = string.Empty;

        if (request.ContentLength.GetValueOrDefault() > 0)
        {
            request.Body.Position = 0;
            using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
            requestBody = await reader.ReadToEndAsync();
            request.Body.Position = 0;

            if (!string.IsNullOrWhiteSpace(requestBody))
            {
                reqBuilder.AppendLine("Body:");
                reqBuilder.AppendLine(FormatJsonIfPossible(requestBody));
            }
        }

        _logger.LogInformation(reqBuilder.ToString());

        // Swap response body to capture it
        var originalBodyStream = context.Response.Body;
        await using var memStream = new MemoryStream();
        context.Response.Body = memStream;

        try
        {
            await _next(context);

            // Read response
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            string responseBodyText = await new StreamReader(context.Response.Body, Encoding.UTF8).ReadToEndAsync();
            context.Response.Body.Seek(0, SeekOrigin.Begin);

            object? responseContent = null;
            var contentType = context.Response.ContentType ?? string.Empty;
            bool looksLikeJson = contentType.Contains("application/json", StringComparison.OrdinalIgnoreCase) ||
                IsJson(responseBodyText);

            if (looksLikeJson && !string.IsNullOrWhiteSpace(responseBodyText))
            {
                try
                {
                    responseContent = JsonSerializer.Deserialize<object>(responseBodyText, _jsonOptions);
                }
                catch
                {
                    responseContent = responseBodyText;
                }
            }
            else
            {
                responseContent = responseBodyText;
            }

            int status = context.Response.StatusCode;

            object wrapper;

            if (status >= 200 && status < 300)
            {
                wrapper = Response<object>.Success(responseContent!, null, status);
            }
            else
            {
                wrapper = Response<object>.Failure(null, string.IsNullOrWhiteSpace(responseBodyText) ? null : new[] { responseBodyText }, status);
            }

            var wrappedJson = JsonSerializer.Serialize(wrapper, _jsonOptions);

            context.Response.Body = originalBodyStream;
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.ContentLength = Encoding.UTF8.GetByteCount(wrappedJson);

            await context.Response.WriteAsync(wrappedJson);
        }
        catch (Exception ex)
        {
            string errorMessage = "";
            int status = 0;
            _logger.LogError(ex, "Unhandled exception while processing request");
            context.Response.Body = originalBodyStream;

            switch (ex)
            {
                case ValidationException vex:
                    errorMessage = vex.Message;
                    status = 400;
                    break;

                case IdentityException iex:
                    errorMessage = iex.Message;
                    status = 401;
                    break;

                case NotFoundException nfe:
                    errorMessage = nfe.Message;
                    status = 404;
                    break;

                default:
                    errorMessage = "An unexpected error occurred, check the logs";
                    status = 500;
                    break;
            }

            var failure = Response<object>.Failure(errorMessage, new List<string>(), status);
            var json = JsonSerializer.Serialize(failure, _jsonOptions);
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/json; charset=utf-8";
            await context.Response.WriteAsync(json);
        }
        finally
        {
            // restore body in case of other middleware expectations
            context.Response.Body = originalBodyStream;
        }
    }

    private static bool IsJson(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) 
        {
            return false;
        } 

        s = s.TrimStart();

        return s.StartsWith("{") || s.StartsWith("[");
    }

    private string FormatJsonIfPossible(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) 
        {
            return s;
        }

        try
        {
            using var doc = JsonDocument.Parse(s);
            var obj = ConvertJsonElement(doc.RootElement);

            return JsonSerializer.Serialize(obj, _jsonOptions);
        }
        catch
        {
            return s;
        }
    }

    private static object? ConvertJsonElement(JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                var dict = new Dictionary<string, object?>();

                foreach (var prop in element.EnumerateObject())
                {
                    dict[prop.Name] = ConvertJsonElement(prop.Value);
                }

                return dict;

            case JsonValueKind.Array:
                var list = new List<object?>();

                foreach (var item in element.EnumerateArray())
                {
                    list.Add(ConvertJsonElement(item));
                }

                return list;
            case JsonValueKind.String:
                return element.GetString();

            case JsonValueKind.Number:
                if (element.TryGetInt64(out var l)) return l;
                if (element.TryGetDouble(out var d)) return d;
                return element.GetRawText();

            case JsonValueKind.True: return true;
            case JsonValueKind.False: return false;
            case JsonValueKind.Null: return null;

            default: return element.GetRawText();
        }
    }
}


