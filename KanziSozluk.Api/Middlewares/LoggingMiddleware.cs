using Serilog.Context;
using System.Security.Claims;

namespace KanziSozluk.Api.Middlewares
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public LoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var username = context.User?.Identity?.IsAuthenticated == true
                ? context.User.Identity.Name
                : null;

            var userId = context.User?.Identity?.IsAuthenticated == true
                ? context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                : null;

            int statusCode = context.Response.StatusCode;
            string statusColor = statusCode != 200 && statusCode != 201 && statusCode != 204 ? "#e74c3c" : "#2ecc71";

            using (LogContext.PushProperty("StatusColor", statusColor?.Replace("\"", "")))
            using (LogContext.PushProperty("RequestMethod", context.Request.Method?.Replace("\"", "")))
            using (LogContext.PushProperty("UserId", userId?.Replace("\"", "")))
            using (LogContext.PushProperty("Username", username?.Replace("\"", "")))
            {
                await _next(context);
            }
        }
    }
}
