using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace FoodDeliverySystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AllowAnonymous]
    public class CultureController : Controller
    {
        [HttpPost]
        public IActionResult SetCulture(string culture, string returnUrl)
        {
            var supportedCultures = new[] { "en", "ar", "fr" }; 

            if (!supportedCultures.Contains(culture))
            {
                culture = "en";
            }

            var cultureInfo = new CultureInfo(culture);

            var cookieValue = CookieRequestCultureProvider.MakeCookieValue(
                new RequestCulture(cultureInfo, cultureInfo)
            );

            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                cookieValue,
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    IsEssential = true,
                    Path = "/",
                    SameSite = SameSiteMode.Lax
                });

            if (string.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl))
            {
                returnUrl = Url.Action("Index", "Home", new { area = "Admin" });
            }

            return LocalRedirect(returnUrl);
        }
    }
}
