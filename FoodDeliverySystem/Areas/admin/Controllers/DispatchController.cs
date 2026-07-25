using BL.Contract;
using BL.Dtos;
using BL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace YourProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DispatchController : Controller
    {
        private readonly Iorder _orderService;
        private readonly IDriver _driverService;
        // private readonly IDriverService _driverService;

        public DispatchController(Iorder orderService, IDriver driverService)
        {
            _orderService = orderService;
            _driverService = driverService;
            // _driverService = driverService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var orders = await _orderService.GetOrdersByStatusAsync();

            var availableDrivers = await _driverService.GetAvailableDriversWithImagesAsync();

            ViewBag.Drivers = availableDrivers;

            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignDriver(Guid orderId, Guid driverId)
        {
            var success = await _orderService.AssignDriverToOrderAsync(orderId, driverId);

            if (success)
            {
                TempData["SuccessMessage"] = "تم تعيين المندوب بنجاح! 🚀";
            }
            else
            {
                TempData["ErrorMessage"] = "حدث خطأ أثناء تعيين المندوب.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}