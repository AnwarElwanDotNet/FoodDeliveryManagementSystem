using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Controllers
{
    public class RestaurantController : Controller
    {
        public IActionResult Details(Guid id)
        {
            return View();
        }
    }
}
