using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationAutherizationAPI.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IWebHostEnvironment _environment;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger,
            IWebHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unhandled exception. TraceId: {TraceId}, Path: {Path}", context.TraceIdentifier,
                    context.Request.Path);

                if (context.Response.HasStarted)
                {
                    throw;
                }

                await HandleExceptionAsync(context, ex);
            }
        }


        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.Clear();

            var (statusCode, title) = GetExceptionDetails(exception);

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";

            var problemDetails = new ProblemDetails
            {
                Type = $"https://httpstatuses.com/{statusCode}",
                Title = title,
                Status = statusCode,
                Detail = "An unexpected error occurred while processing your request.",
                Instance = context.Request.Path
            };

            problemDetails.Extensions["traceId"] = context.TraceIdentifier;

            // Expose original exception details only in Development.
            if (_environment.IsDevelopment())
            {
                var stackTrace = new StackTrace(exception, true);

                var origin = stackTrace.GetFrames()? .FirstOrDefault(frame => frame.GetFileLineNumber() > 0);

                var method = origin?.GetMethod();

                problemDetails.Detail = exception.Message;

                problemDetails.Extensions["exceptionType"] = exception.GetType().FullName;

                problemDetails.Extensions["source"] = exception.Source;

                problemDetails.Extensions["method"] = method is null ? null
                        : $"{method.DeclaringType?.FullName}.{method.Name}";

                problemDetails.Extensions["file"] = origin?.GetFileName();
                problemDetails.Extensions["lineNumber"] = origin?.GetFileLineNumber();
                problemDetails.Extensions["columnNumber"] = origin?.GetFileColumnNumber();
            }

            await context.Response.WriteAsJsonAsync(problemDetails, cancellationToken: context.RequestAborted);
        }


        private static (int StatusCode, string Title) GetExceptionDetails(Exception exception)
        {
            return exception switch
            {
                ArgumentNullException => (StatusCodes.Status400BadRequest, "Invalid Argument"),

                ArgumentException => (StatusCodes.Status400BadRequest, "Invalid Argument"),

                KeyNotFoundException => (StatusCodes.Status404NotFound, "Resource Not Found"),

                UnauthorizedAccessException => (StatusCodes.Status403Forbidden, "Forbidden"),

                TimeoutException => (StatusCodes.Status504GatewayTimeout, "Request Timeout"),

                // all other exceptions will be treated as internal server errors
                _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
            };
        }
    }
}