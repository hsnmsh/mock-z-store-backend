using Microsoft.AspNetCore.Builder;
using MockZStore.BuildingBlocks.Infrastructure.Middlewares;

namespace MockZStore.BuildingBlocks.Infrastructure.Extensions
{
    public static class RequestResponseLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestResponseLogging(this IApplicationBuilder app)
        {
            return app.UseMiddleware<RequestResponseLoggingMiddleware>();
        }
    }
}
