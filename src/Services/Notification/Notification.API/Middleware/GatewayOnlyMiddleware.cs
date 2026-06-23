using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Notification.API.Middleware
{
    /// <summary>
    /// Middleware to enforce that requests to the service are routed through the API Gateway.
    /// </summary>
    public class GatewayOnlyMiddleware
    {
        private readonly RequestDelegate _next;
        private const string GatewayHeaderName = "X-Gateway-Secret";
        private const string GatewaySecret = "ShopEasySecret2026!";

        /// <summary>
        /// Initializes a new instance of the <see cref="GatewayOnlyMiddleware"/> class.
        /// </summary>
        public GatewayOnlyMiddleware(RequestDelegate next)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
        }

        /// <summary>
        /// Invokes the middleware to validate the gateway header.
        /// </summary>
        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLowerInvariant() ?? "";

            // Allow health checks, metrics, swagger metadata, and gRPC to bypass the gateway check
            if (path.StartsWith("/health") || 
                path.StartsWith("/metrics") || 
                path.StartsWith("/swagger") || 
                path.Contains("swagger-ui") ||
                (context.Request.ContentType != null && context.Request.ContentType.StartsWith("application/grpc", StringComparison.OrdinalIgnoreCase)))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.TryGetValue(GatewayHeaderName, out var extractedSecret) ||
                extractedSecret != GatewaySecret)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new 
                { 
                    error = "Direct API access is forbidden. Please route all requests through the API Gateway (http://localhost:5000)." 
                });
                return;
            }

            await _next(context);
        }
    }
}
