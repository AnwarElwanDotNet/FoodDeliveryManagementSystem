using BL.Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace FoodDeliverySystem.Controllers
{
    [Authorize(Roles = "User")]
    public class PaymentController : Controller
    {
        private readonly Iorder _orderService;
        private readonly IUserService _userService;

        public PaymentController(Iorder orderService, IUserService userService)
        {
            _orderService = orderService;
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userService.GetLoggedInUser();

            var orders = await _orderService.GetUserOrdersAsync(userId);

            var pendingOrder = orders
                .Where(o => o.CurrentState == "Pending")
                .OrderByDescending(o => o.CreatedDate)
                .FirstOrDefault();

            if (pendingOrder == null)
            {
                TempData["Error"] = "لا يوجد طلب بانتظار الدفع حاليًا.";
                return RedirectToAction("Index", "Cart");
            }

            ViewBag.OrderId = pendingOrder.Id;
            ViewBag.TotalAmount = pendingOrder.TotalPrice;

            return View();
        }
    }
}