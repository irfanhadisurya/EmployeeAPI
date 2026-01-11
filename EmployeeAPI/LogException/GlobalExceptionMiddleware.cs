using System.Text.Json;

namespace EmployeeAPI.LogException
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred.");
               await HandleExceptionAsync(context,ex);
            }
        }
        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var statusCode = StatusCodes.Status500InternalServerError;
            var response = JsonSerializer.Serialize(new { 
                StatusCode = statusCode,
                Message = "An unexpected error occurred.",
                Detail = exception.Message

            });
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
          
            return context.Response.WriteAsJsonAsync(response);
        }
    }
}
