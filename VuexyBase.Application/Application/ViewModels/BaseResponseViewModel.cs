using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace VuexyBase.Application.Application.ViewModels;

/// <summary>
/// نموذج الاستجابة الأساسي لجميع العمليات
/// </summary>
public sealed class BaseResponse<T>
{
    [JsonPropertyName("isSuccess")]
    public bool IsSuccess { get; set; }
    
    [JsonPropertyName("message")]
    public string? Message { get; set; }
    
    [JsonPropertyName("data")]
    public T? Data { get; set; }

    public BaseResponse()
    {
    }

    public BaseResponse(bool isSuccess, string? message, T? data)
    {
        IsSuccess = isSuccess;
        Message = message;
        Data = data;
    }

    public static BaseResponse<T> Success(T? data = default, string? message = null)
        => new BaseResponse<T>(true, message, data);

    public static BaseResponse<T> Fail(string? message = null)
        => new BaseResponse<T>(false, message, default);
}

// Helpers بدون داتا:
public static class BaseResponse
{
    public static BaseResponse<object?> Success(string? message = null)
        => BaseResponse<object?>.Success(null, message);

    public static BaseResponse<object?> Fail(string? message = null)
        => BaseResponse<object?>.Fail(message);
}
