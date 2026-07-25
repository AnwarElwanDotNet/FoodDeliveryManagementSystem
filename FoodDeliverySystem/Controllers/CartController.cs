using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Controllers
{

    [Authorize(Roles = "User")]
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}