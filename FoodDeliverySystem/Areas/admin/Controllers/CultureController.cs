using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace FoodDeliverySystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CultureController : Controller
    {
        [HttpPost]
        public IActionResult SetCulture(string culture, string returnUrl)
        {
            // 🔥 السماح باللغات المدعومة فقط
            var supportedCultures = new[] { "en", "ar", "fr" }; // إضافة دعم للغة الفرنسية

            if (!supportedCultures.Contains(culture))
            {
                culture = "en"; // fallback آمن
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

            // 🔥 حماية من open redirect
            if (string.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl))
            {
                returnUrl = Url.Action("Index", "Home", new { area = "Admin" });
            }

            return LocalRedirect(returnUrl);
        }
    }
}
