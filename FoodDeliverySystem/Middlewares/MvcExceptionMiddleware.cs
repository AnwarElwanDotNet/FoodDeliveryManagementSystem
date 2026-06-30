using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;

namespace FoodDeliverySystem.Middlewares
{
    public class MvcExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<MvcExceptionMiddleware> _logger;

        public MvcExceptionMiddleware(
            RequestDelegate next,
            ILogger<MvcExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled MVC Exception");

                // لو الرد بدأ بالفعل متكملش
                if (context.Response.HasStarted)
                    throw;

                context.Response.Clear();

                // تحويل مباشر لصفحة error (أفضل ممارسة في MVC)
                context.Response.Redirect(
                    $"/Error?message={Uri.EscapeDataString(GetSafeMessage(ex))}"
                );
            }
        }

        private string GetSafeMessage(Exception ex)
        {
#if DEBUG

            return ex.Message;
#else
            return "Something went wrong. Please try again later.";
#endif
        }
    }
}