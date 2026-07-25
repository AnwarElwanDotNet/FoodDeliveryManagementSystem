using BL.Contract;
using FoodDeliverySystem.Areas.admin.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Areas.admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly Iorder _orderService;
        public HomeController(Iorder iorder)
        {
            _orderService = iorder;
        }
        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel
            {
                TodayOrdersCount = await _orderService.GetTodayOrdersCountAsync(),
                TodayRevenue = await _orderService.GetTodayRevenueAsync(),
                ActiveOrdersCount = await _orderService.GetActiveOrdersCountAsync(),
                DeliveredOrdersCount = await _orderService.GetDeliveredOrdersCountAsync(),

                RecentOrders = await _orderService.GetRecentOrdersAsync(5),
                SalesStatistics = await _orderService.GetSalesStatisticsAsync(7)
            };
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetSalesData(int days)
        {
            var data = await _orderService.GetSalesStatisticsAsync(days);
            return Json(data);
        }
    }
}
