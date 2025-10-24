using VuexyBase.Application.Application.ViewModels;

namespace VuexyBase.Application.Application.Services
{
    public interface IErrorService
    {
        ErrorViewModel GetErrorInfo(int statusCode, string errorId = null, string requestPath = null);
    }

    public class ErrorService : IErrorService
    {
        public ErrorViewModel GetErrorInfo(int statusCode, string errorId = null, string requestPath = null)
        {
            var errorInfo = GetErrorDetails(statusCode);
            
            return new ErrorViewModel
            {
                StatusCode = statusCode,
                ErrorId = errorId ?? Guid.NewGuid().ToString(),
                Title = errorInfo.Title,
                Message = errorInfo.Message,
                Description = errorInfo.Description,
                Icon = errorInfo.Icon,
                Color = errorInfo.Color,
                Timestamp = DateTime.UtcNow,
                RequestPath = requestPath
            };
        }

        private static (string Title, string Message, string Description, string Icon, string Color) GetErrorDetails(int statusCode)
        {
            return statusCode switch
            {
                400 => ("Bad Request", "The request was invalid or cannot be served.", "Please check your request and try again.", "alert-triangle", "#ffc107"),
                401 => ("Unauthorized", "You need to be logged in to access this resource.", "Please log in to continue.", "user-x", "#17a2b8"),
                403 => ("Forbidden", "You don't have permission to access this resource.", "Contact your administrator if you believe this is a mistake.", "shield-x", "#dc3545"),
                404 => ("Page Not Found", "The page you are looking for doesn't exist.", "The page might have been moved, deleted, or you entered the wrong URL.", "search", "#6f42c1"),
                405 => ("Method Not Allowed", "The request method is not supported for this resource.", "Please try a different approach.", "x-circle", "#6c757d"),
                408 => ("Request Timeout", "The request took too long to process.", "Please try again with a simpler request.", "clock", "#fd7e14"),
                429 => ("Too Many Requests", "You've made too many requests in a short time.", "Please wait a moment before trying again.", "zap", "#ffc107"),
                500 => ("Internal Server Error", "Something went wrong on our end.", "We're working to fix this issue. Please try again later.", "server", "#dc3545"),
                502 => ("Bad Gateway", "The server received an invalid response.", "This is usually temporary. Please try again in a few minutes.", "wifi-off", "#fd7e14"),
                503 => ("Service Unavailable", "The service is temporarily unavailable.", "We're performing maintenance. Please try again later.", "tool", "#20c997"),
                504 => ("Gateway Timeout", "The server didn't respond in time.", "This is usually temporary. Please try again.", "clock", "#6c757d"),
                _ => ("Error", "An unexpected error occurred.", "Please try again or contact support if the problem persists.", "alert-circle", "#6c757d")
            };
        }
    }
}
