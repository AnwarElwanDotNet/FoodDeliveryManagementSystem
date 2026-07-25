using BL.Contract;
using BL.Dtos;
using FoodDeliverySystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace FoodDeliverySystem.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly IAddress _address;
        private readonly IUserService _userService;

        public HomeController(
            IAddress address,
            IUserService userService)
        {
            _address = address;
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userService.GetLoggedInUser();

            var address = await _address.GetAddressByUserIdAsync(userId);

            var model = new HomeViewModel
            {
                Address = address,
                Restaurants = new List<RestaurantListDto>()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}