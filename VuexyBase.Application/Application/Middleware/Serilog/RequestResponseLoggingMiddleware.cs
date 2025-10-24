using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Domain.Entities.Logs;

namespace VuexyBase.Application.Application.Middleware.Serilog
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

        public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            _logger.LogInformation($"test test");
            var endpoint = context.GetEndpoint();
            var routeData = context.GetRouteData();
            var controllerName = routeData.Values["controller"]?.ToString();
            string actionName = routeData.Values["action"]?.ToString(); ;


            Type? controllerType = null;

            // Fallback to reflection if endpoint is not resolved
            if (!string.IsNullOrEmpty(controllerName))
            {
                controllerType = AppDomain.CurrentDomain
                    .GetAssemblies()
                    .SelectMany(a => a.GetTypes())
                    .FirstOrDefault(t =>
                        t.Name.Equals(controllerName + "Controller", StringComparison.OrdinalIgnoreCase) &&
                        typeof(IApiLoggable).IsAssignableFrom(t));
            }

            if (controllerType == null)
            {
                await _next(context);
                return;
            }

            var logEntry = new Log();
            Exception capturedException = null;

            HttpRequest request = context.Request;
            logEntry.Method = request.Method;
            logEntry.Path = request.Path + request.PathBase;
            logEntry.Hostname = request.Host.Value;
            logEntry.QueryString = request.QueryString.HasValue ? request.QueryString.Value : string.Empty;
            logEntry.IpAddress = context.Connection.RemoteIpAddress?.ToString();
            logEntry.UserAgent = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (endpoint != null)
            {
                var cad = endpoint.Metadata.GetMetadata<ControllerActionDescriptor>();
                if (cad != null)
                {
                    // e.g. "App.Http.Controllers.Admin.ProviderUpdatesController@ShowUpdateRequest"
                    logEntry.ControllerAction = $"{cad.ControllerTypeInfo.FullName}@{cad.ActionName}";
                }
            }

            request.EnableBuffering();
            if (request.ContentType != null && request.ContentType.StartsWith("multipart/form-data", StringComparison.OrdinalIgnoreCase))
            {
                var formFields = new Dictionary<string, string>();
                var filesInfo = new List<object>();

                if (!request.HasFormContentType)
                {
                    // You have to read it first to enable accessing form
                    await request.ReadFormAsync();
                }

                foreach (var field in request.Form.Where(f => f.Value.Count > 0))
                {
                    formFields[field.Key] = field.Value.ToString();
                }

                foreach (var file in request.Form.Files)
                {
                    filesInfo.Add(new
                    {
                        file.Name,
                        file.FileName,
                        file.Length,
                        file.ContentType
                    });
                }

                logEntry.RequestBody = JsonConvert.SerializeObject(new
                {
                    Fields = formFields,
                    Files = filesInfo
                }, Formatting.Indented);
            }
            else
            {
                using (var reader = new StreamReader(request.Body, leaveOpen: true))
                {
                    logEntry.RequestBody = await reader.ReadToEndAsync();
                    request.Body.Position = 0;
                }
            }
            logEntry.AdminUser = context.User.Identity?.Name
                ?? context.User.FindFirst(ClaimTypes.Email)?.Value
                ?? context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            // ✅ 2- Module + Operation
            var path = context.Request.Path.ToString();
            var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

            if (segments.Length >= 2)
            {
                logEntry.Module = segments[0]; // اسم الـ Controller
                var action = segments[1].ToLower();

                if (action.Contains("edit") || action.Contains("changestate") || action.Contains("updatestatus") || context.Request.Method == "PUT")
                    logEntry.Operation = "Edit";
                else if (action.Contains("delete") || context.Request.Method == "DELETE")
                    logEntry.Operation = "Delete";
                else if (action.Contains("create") || context.Request.Method == "POST")
                    logEntry.Operation = "Add";
                else
                    logEntry.Operation = "Other";
            }



            logEntry.RequestHeaders = JsonConvert.SerializeObject(
                request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString()));

            var originalBodyStream = context.Response.Body;
            using var responseBuffer = new MemoryStream();

            var stopwatch = Stopwatch.StartNew();
            context.Response.Body = responseBuffer;

            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                capturedException = ex;
                context.Response.StatusCode = 500; // Optional: ensure status code is set
            }
            finally
            {
                stopwatch.Stop();
                logEntry.Elapsed = stopwatch.Elapsed.TotalSeconds;
                logEntry.ResponseStatusCode = context.Response.StatusCode;

                responseBuffer.Seek(0, SeekOrigin.Begin);
                logEntry.ResponseBody = await new StreamReader(responseBuffer).ReadToEndAsync();
                logEntry.ResponseHeaders = JsonConvert.SerializeObject(
                    context.Response.Headers.ToDictionary(h => h.Key, h => h.Value.ToString()));

                responseBuffer.Seek(0, SeekOrigin.Begin);
                await responseBuffer.CopyToAsync(originalBodyStream);
                context.Response.Body = originalBodyStream;
                logEntry.MemoryUsage = Process.GetCurrentProcess().WorkingSet64 / 1_048_576;
                using (_logger.BeginScope(new Dictionary<string, object> { { "FilterType", "dummy_filter" } }))
                {
                    if (capturedException != null)
                    {
                        logEntry.ExceptionDetails = capturedException.ToString();

                        _logger.LogError("HTTP Log {@Method} {@Path} {@QueryString} {@Elapsed} {@RequestBody} {@ResponseBody} {@RequestHeaders} {@ResponseHeaders} {@ResponseStatusCode} {@ExceptionDetails} {@ControllerAction} {@Hostname} {@MemoryUsageBytes} {@IPAddress} {@UserAgent} {@AdminUser}  {@Module} {@Operation} ",
                            logEntry.Method,
                            logEntry.Path,
                            logEntry.QueryString,
                            logEntry.Elapsed,
                            logEntry.RequestBody,
                            logEntry.ResponseBody,
                            logEntry.RequestHeaders,
                            logEntry.ResponseHeaders,
                            logEntry.ResponseStatusCode,
                            logEntry.ExceptionDetails,
                            logEntry.ControllerAction,
                            logEntry.Hostname,
                            logEntry.MemoryUsage,
                            logEntry.IpAddress,
                            logEntry.UserAgent,
                            logEntry.AdminUser,
                            logEntry.Module,
                            logEntry.Operation
                            );


                        throw capturedException; // rethrow after logging
                    }
                    else
                    {
                        _logger.LogInformation("HTTP Log {@Method} {@Path} {@QueryString} {@Elapsed} {@RequestBody} {@ResponseBody} {@RequestHeaders} {@ResponseHeaders} {@ResponseStatusCode} {@ControllerAction} {@Hostname} {@MemoryUsage} {@IpAddress} {@UserAgent} {@AdminUser}  {@Module} {@Operation} ",
                            logEntry.Method,
                            logEntry.Path,
                            logEntry.QueryString,
                            logEntry.Elapsed,
                            logEntry.RequestBody,
                            logEntry.ResponseBody,
                            logEntry.RequestHeaders,
                            logEntry.ResponseHeaders,
                            logEntry.ResponseStatusCode,
                            logEntry.ControllerAction,
                            logEntry.Hostname,
                            logEntry.MemoryUsage,
                            logEntry.IpAddress,
                            logEntry.UserAgent,
                            logEntry.AdminUser,
                            logEntry.Module,
                            logEntry.Operation
                            );
                    }
                }
                //using (var scope = context.RequestServices.CreateScope())
                //{
                //    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                //    logEntry.TimeStamp = DateTime.UtcNow;

                //    db.Logs.Add(logEntry);
                //    await db.SaveChangesAsync();
                //}
            }
        }
    }

}
