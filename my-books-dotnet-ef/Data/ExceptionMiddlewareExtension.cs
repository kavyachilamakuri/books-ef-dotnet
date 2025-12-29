using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using System.Net;
using System.Text.Json;

namespace my_books_dotnet_ef.Data
{
    public static class ExceptionMiddlewareExtension
    {
        public static void ConfigureBuildInExceptionHandler(this IApplicationBuilder app)
        {
            app.UseExceptionHandler(err =>
            {
                err.Run(async context =>
                {
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    context.Response.ContentType = "application/json";

                    var contextFailure = context.Features.Get<IExceptionHandlerFeature>();
                    var contextRequest = context.Features.Get<IHttpRequestFeature>();

                    if (contextFailure != null)
                    {
                        var error = new ErrorVM
                        {
                            StatusCode = context.Response.StatusCode,
                            Message = contextFailure.Error.Message,
                            Path = contextRequest?.Path
                        };

                        await context.Response.WriteAsync(
                            JsonSerializer.Serialize(error)
                        );
                    }
                });
            });
        }
    }
}
