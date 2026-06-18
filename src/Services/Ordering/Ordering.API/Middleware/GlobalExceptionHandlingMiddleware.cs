using System;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using NexusBridge.Shared.Exceptions;
using Polly.CircuitBreaker;

namespace Ordering.API.Middleware
{
    /// <summary>
    /// Middleware for global exception handling.
    /// Logs full exception details internally and returns clean error models to clients.
    /// </summary>
    public class GlobalExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalExceptionHandlingMiddleware"/> class.
        /// </summary>
        public GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Invokes the middleware.
        /// </summary>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var traceId = Activity.Current?.Id ?? context.TraceIdentifier;

                _logger.LogError(ex,
                    "An unhandled exception occurred. Path: {RequestPath}, Method: {RequestMethod}, TraceId: {TraceId}",
                    context.Request.Path,
                    context.Request.Method,
                    traceId);

                await HandleExceptionAsync(context, ex, traceId);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception, string traceId)
        {
            context.Response.ContentType = "application/json";

            var (statusCode, message) = exception switch
            {
                AppException appEx when appEx.ErrorType == ErrorType.NotFound => (HttpStatusCode.NotFound, appEx.Message),
                AppException appEx when appEx.ErrorType == ErrorType.Conflict => (HttpStatusCode.Conflict, appEx.Message),
                AppException appEx when appEx.ErrorType == ErrorType.BadRequest => (HttpStatusCode.BadRequest, appEx.Message),
                AppException appEx when appEx.ErrorType == ErrorType.Forbidden => (HttpStatusCode.Forbidden, appEx.Message),
                AppException appEx when appEx.ErrorType == ErrorType.Validation => (HttpStatusCode.BadRequest, appEx.ValidationErrors != null && appEx.ValidationErrors.Any() ? "Validation failed: " + string.Join(", ", appEx.ValidationErrors.Select(e => $"{e.Field}: {e.Message}")) : appEx.Message),
                BrokenCircuitException => (
                    HttpStatusCode.ServiceUnavailable,
                    "One of our external microservices is temporarily unavailable. Please try again later."),
                UnauthorizedAccessException uae => (
                    HttpStatusCode.Unauthorized,
                    uae.Message),
                _ => (
                    HttpStatusCode.InternalServerError,
                    "An unexpected error occurred on the server.")
            };

            context.Response.StatusCode = (int)statusCode;

            var response = new ApiErrorResponse
            {
                StatusCode = context.Response.StatusCode,
                Message = message
            };

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            return context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
        }
    }
}
