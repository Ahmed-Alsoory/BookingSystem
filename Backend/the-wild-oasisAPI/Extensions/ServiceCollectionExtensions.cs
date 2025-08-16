
using Microsoft.AspNetCore.Mvc;


namespace CRUDExample.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
     


            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var problemDetails = new ValidationProblemDetails(context.ModelState)
                    {
                        Status = StatusCodes.Status400BadRequest,
                        Title = "خطأ في التحقق من البيانات",
                        Type = "https://yourdomain.com/errors/validation-error",
                        Detail = "الرجاء مراجعة الأخطاء المحددة للحقول."
                    };

                    problemDetails.Extensions.Add("traceId", context.HttpContext.TraceIdentifier);

                    var allErrors = context.ModelState.Values
                                           .SelectMany(v => v.Errors)
                                           .Select(e => e.ErrorMessage)
                                           .ToList();
                    problemDetails.Extensions.Add("allMessages", allErrors);

                    return new BadRequestObjectResult(problemDetails)
                    {
                        ContentTypes = { "application/problem+json" }
                    };
                };
            });

            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            services.AddCors((options) =>
             options.AddDefaultPolicy(policy =>
             {
                 policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
             })

            );

            return services; 
        }
    }
}
