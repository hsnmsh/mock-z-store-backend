namespace MockZStore.BuildingBlocks.Abstractions.Models
{
   
    public record Response<T>
    {
        public T? Data { get; init; }
        public bool IsSuccess { get; init; }
        public string? Message { get; init; }
        public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();
        public int StatusCode { get; init; }
        public DateTimeOffset Timestamp { get; init; }

        public Response()
        {
            Timestamp = DateTimeOffset.UtcNow;
            IsSuccess = true;
            StatusCode = 200;
            Errors = Array.Empty<string>();
        }

        public Response(T? data, bool isSuccess, string? message = null, IEnumerable<string>? errors = null, int statusCode = 200)
        {
            Data = data;
            IsSuccess = isSuccess;
            Message = message;
            Errors = errors is null ? Array.Empty<string>() : new List<string>(errors);
            StatusCode = statusCode;
            Timestamp = DateTimeOffset.UtcNow;
        }

        public static Response<T> Success(T data, string? message = null, int statusCode = 200)
            => new Response<T>(data, true, message, null, statusCode);

        public static Response<T> Failure(string? message = null, IEnumerable<string>? errors = null, int statusCode = 400)
            => new Response<T>(default, false, message, errors, statusCode);
    }
}
