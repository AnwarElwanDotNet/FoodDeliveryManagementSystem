using System.Net;
using System.Text.Json;
using WebApi.Models;

namespace WebApi.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IWebHostEnvironment _env;

        public ExceptionMiddleware(RequestDelegate next, IWebHostEnvironment env)
        {
            _next = next;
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
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var message = _env.IsDevelopment()
                    ? ex.Message
                    : "Internal server error";

                var response = ApiResponse<string>.ServerError(message);

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(response));
            }
        }
    }
}