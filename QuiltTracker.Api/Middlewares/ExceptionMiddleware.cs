using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using System;
using System.Net;
using System.Text;

namespace QuiltTracker.Api.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _logger = logger;
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            bool exceptionHandled = false;
            var responseBodyStream = new MemoryStream();
            var bodyStream = httpContext.Response.Body;
            httpContext.Response.Body = responseBodyStream;
            try
            {
                await _next(httpContext);
            }
            catch (HttpStatusCodeException ex)
            {
                LogExceptionAsync(ex);
                responseBodyStream = HandleExceptionAsync(httpContext, ex, ex.StatusCode);
                exceptionHandled = true;
            }
            catch(UnauthorizedAccessException ex)
            {
                LogUnhandledExceptionAsync(ex);
                responseBodyStream = HandleExceptionAsync(httpContext, ex, HttpStatusCode.Unauthorized);
                exceptionHandled = true;
            }
            catch (Exception ex)
            {
                LogUnhandledExceptionAsync(ex);
                responseBodyStream = HandleExceptionAsync(httpContext, ex, HttpStatusCode.InternalServerError);
                exceptionHandled = true;

            }
            if (!exceptionHandled)
            {
                responseBodyStream.Seek(0, SeekOrigin.Begin);
                var responseBody = new StreamReader(responseBodyStream).ReadToEnd();
                var data = JsonConvert.DeserializeObject<ResponseModelBase>(responseBody);
                if (data != null)
                {
                    if (data.statusCode == HttpStatusCode.OK)
                    {
                        //   _logger.LogInformation($"Success: {data.Message}");
                    }
                    else
                    {
                        LogExceptionAsync(new HttpStatusCodeException(data.statusCode, data.Message));
                    }
                }

            }
            responseBodyStream.Seek(0, SeekOrigin.Begin);
            await responseBodyStream.CopyToAsync(bodyStream);
        }
        private async Task<string> ReadBodyFromRequest(HttpRequest request)
        {
            request.EnableBuffering();
            using var streamReader = new StreamReader(request.Body, leaveOpen: true);
            var requestBody = await streamReader.ReadToEndAsync();
            request.Body.Position = 0;
            return requestBody;
        }
        private void LogUnhandledExceptionAsync(Exception ex)
        {
            _logger.LogError(ex, $"Unhandeled Exception: {ex.Message}");
        }
        private void LogExceptionAsync(HttpStatusCodeException ex)
        {

            switch (ex.StatusCode)
            {
                case HttpStatusCode.BadRequest:
                    _logger.LogError(ex, $"Bad Request: {ex.Message}");
                    break;
                case HttpStatusCode.InternalServerError:
                    _logger.LogError(ex, $"Internal server error: {ex.Message}");
                    break;
                case HttpStatusCode.Unauthorized:
                    _logger.LogError(ex, $"Unauthorized: {ex.Message}");
                    break;
                default:
                    _logger.LogError(ex, $"Unhandeled Exception: {ex.Message}");
                    break;
            }
        }
        private MemoryStream HandleExceptionAsync(HttpContext context, Exception exception, HttpStatusCode code)
        {
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.StatusCode = (int)code;

            var error = JsonConvert.SerializeObject(new ResponseModelBase()
            {
                statusCode = code,
                Message = code == HttpStatusCode.InternalServerError ? "Something went wrong. Please try again later." : exception.Message,
                ErrorType = "Toast"
            }, new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            });
            var responseBodyStream = new MemoryStream(Encoding.UTF8.GetBytes(error));
            return responseBodyStream;
        }
    }
}
