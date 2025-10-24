using Microsoft.AspNetCore.Http;

namespace VuexyBase.Application.Common.Results
{
    public class Result<T>
    {

        public bool IsSuccess { get; set; }
        public int StatusCode { get; }
        public string? Message { get; }
        public T? Data { get; set; }

        // Private constructor to enforce creation via static methods
        private Result(bool isSuccess, int statusCode, string? message, T? data)
        {
            IsSuccess = isSuccess;
            StatusCode = statusCode;
            Message = message;
            Data = data;
        }

        public static Result<T> Success(T data, string? successMessageKey = null)
        {
            // var localizedMessage = LocalizerHelper.Localize(successMessageKey);
            return new Result<T>(true, StatusCodes.Status200OK, successMessageKey, data);
        }

        public static Result<T> Fail(string errorMessageKey, int statusCode = StatusCodes.Status400BadRequest)
        {
            // var localizedMessage = LocalizerHelper.Localize(errorMessageKey);
            return new Result<T>(false, statusCode, errorMessageKey, default);
        }

        public static Result<T> ValidationErrors(string errorMessage, int statusCode = StatusCodes.Status400BadRequest)
        {
            return new Result<T>(false, statusCode, errorMessage, default);
        }
    }
    public class Result
    {

        public bool IsSuccess { get; set; }
        public int StatusCode { get; }
        public string? Message { get; }

        // Private constructor to enforce creation via static methods
        private Result(bool isSuccess, int statusCode, string? message)
        {
            IsSuccess = isSuccess;
            StatusCode = statusCode;
            Message = message;
        }

        public static Result Success( string? successMessageKey = null)
        {
            // var localizedMessage = LocalizerHelper.Localize(successMessageKey);
            return new Result(true, StatusCodes.Status200OK, successMessageKey);
        }

        public static Result Fail(string errorMessageKey, int statusCode = StatusCodes.Status400BadRequest)
        {
            // var localizedMessage = LocalizerHelper.Localize(errorMessageKey);
            return new Result(false, statusCode, errorMessageKey );
        }

        public static Result ValidationErrors(string errorMessage, int statusCode = StatusCodes.Status400BadRequest)
        {
            return new Result(false, statusCode, errorMessage );
        }
    }
}
