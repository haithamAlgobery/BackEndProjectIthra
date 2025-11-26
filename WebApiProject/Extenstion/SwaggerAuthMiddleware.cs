using Infrastructure.SettingsClass;
using Microsoft.Extensions.Options;
using System.Text;

namespace WebApiProject.Extenstion
{
    public class SwaggerAuthMiddleware {
        //{
        //    private readonly RequestDelegate _next;
        //    private readonly SwaggerAuthOptions _options;

        //    public SwaggerAuthMiddleware(RequestDelegate next, IOptions<SwaggerAuthOptions> options)
        //    {
        //        _next = next;
        //        _options = options.Value;
        //    }

        //    public async Task InvokeAsync(HttpContext context)
        //    {
        //        var path = context.Request.Path.Value;


        //        // إذا كانت الحماية غير مفعلة → لا تعمل أي شيء
        //        if (!_options.Enable)
        //        {
        //            await _next(context);
        //            return;
        //        }

        //        // حماية صفحات Swagger
        //        if (path != null && path.Contains("swagger"))
        //        {
        //            string? authHeader = context.Request.Headers["Authorization"];

        //            // إنشاء النص المتوقع
        //            string expected = "Basic " + Convert.ToBase64String(
        //                Encoding.UTF8.GetBytes($"{_options.Username}:{_options.Password}")
        //            );

        //            if (authHeader != expected)
        //            {
        //                context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Swagger UI\"";
        //                context.Response.StatusCode = 401;
        //                await context.Response.WriteAsync("Unauthorized");
        //                return;
        //            }
        //        }

        //        await _next(context);
        //    }



        private readonly RequestDelegate _next;
        private readonly SwaggerAuthOptions _options;

        public SwaggerAuthMiddleware(RequestDelegate next, IOptions<SwaggerAuthOptions> options)
        {
            _next = next;
            _options = options.Value;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!_options.Enable)
            {
                await _next(context);
                return;
            }



            var path = context.Request.Path.Value;

            // حماية فقط صفحات Swagger
            if (path.Contains("swagger"))
            {
                string auth = context.Request.Headers["Authorization"];

                if (auth != "Basic " + Convert.ToBase64String(
                        Encoding.UTF8.GetBytes($"{_options.Username}:{_options.Password}")))
                {
                    context.Response.Headers["WWW-Authenticate"] = "Basic";
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Unauthorized");
                    return;
                }
            }

            await _next(context);
        }
    }
}
