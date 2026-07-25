using BL.Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace FoodDeliverySystem.Controllers
{
    [Authorize(Roles = "User")]
    public class OrdersController : Controller
    {
        private readonly Iorder _orderService;
        private readonly IUserService _userService;

        public OrdersController(Iorder orderService, IUserService userService)
        {
            _orderService = orderService;
            _userService = userService;
        }

        // ============================================================
        // INDEX (View)
        // ============================================================
        public async Task<IActionResult> Index()
        {
            var userId = _userService.GetLoggedInUser();
            var orders = await _orderService.GetUserOrdersAsync(userId);
            return View(orders);
        }

        // ============================================================
        // DETAILS (View)
        // ============================================================
        public async Task<IActionResult> Details(Guid id)
        {
            var order = await _orderService.GetOrderDetailsAsync(id);
            if (order == null)
                return NotFound();
            return View(order);
        }
    }
}