using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Controllers
{
    [AllowAnonymous]
    public class RestaurantController : Controller
    {
        public IActionResult Details(Guid id)
        {
            return View();
        }
    }
}
