using BL.Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CartController : Controller
    {
        private readonly ICart _cart;

        public CartController(ICart cart)
        {
            _cart = cart;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index()
        {
            try
            {
                var carts = await _cart.GetAllCarts();

                if (carts == null)
                {
                    return RedirectToAction("Index", "Error",
                        new { message = "No carts found" });
                }

                return View(carts);
            }
            catch
            {
                throw; 
            }
        }
    }
}