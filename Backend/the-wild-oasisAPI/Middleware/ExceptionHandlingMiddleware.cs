
using System;
using System.Net;
using System.Text.Json; 
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace YourProject.Presentation.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger; 
        private readonly IHostEnvironment _env;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context); 
            }
            catch (Exception ex) 
            {
                var errorId = Guid.NewGuid().ToString(); // لإنشاء معرف فريد للخطأ
                _logger.LogError(ex, "An unhandled exception occurred. ErrorId: {ErrorId}", errorId); // تسجيل الخطأ

                context.Response.ContentType = "application/problem+json"; // تحديد نوع المحتوى
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError; // رمز الحالة 500

                var problemDetails = new ProblemDetails
                {
                    Status = context.Response.StatusCode,
                    Title = "حدث خطأ غير متوقع في الخادم", // رسالة عامة للمستخدم
                    Type = "https://yourdomain.com/errors/unhandled", // رابط لمزيد من المعلومات
                    Extensions = { { "traceId", context.TraceIdentifier }, { "errorId", errorId } } // معلومات إضافية
                };

                // في بيئة التطوير، أرسل تفاصيل إضافية للمساعدة في التصحيح
                if (_env.IsDevelopment())
                {
                    problemDetails.Detail = ex.Message; // رسالة الاستثناء
                    problemDetails.Extensions.Add("InnerException", ex.InnerException?.Message);
                    problemDetails.Extensions.Add("stackTrace", ex.StackTrace); // Stack Trace
                    problemDetails.Extensions.Add("exceptionType", ex.GetType().Name); // نوع الاستثناء
                }
                else // في بيئة الإنتاج، رسالة عامة فقط
                {
                    problemDetails.Detail = "نعتذر، حدث خطأ داخلي في الخادم. يرجى المحاولة مرة أخرى أو الاتصال بالدعم الفني.";
                }

                // تسلسل كائن ProblemDetails إلى JSON وإرساله كاستجابة
                var json = JsonSerializer.Serialize(problemDetails, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                await context.Response.WriteAsync(json);
            }
        }
    }
}
