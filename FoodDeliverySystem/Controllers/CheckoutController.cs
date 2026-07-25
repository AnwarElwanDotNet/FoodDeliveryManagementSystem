using BL.Contract;
using BL.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Controllers
{
    [Authorize(Roles = "User")]
    public class CheckoutController : Controller
    {
        private readonly IAddress _addressService;
        private readonly IUserService _userService;
        private readonly ICart _cartService;

        public CheckoutController(
            IAddress addressService,
            IUserService userService,
            ICart cartService)
        {
            _addressService = addressService;
            _userService = userService;
            _cartService = cartService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userService.GetLoggedInUser();

            var addresses = await _addressService.GetAddressByUserId(userId);

            ViewBag.Addresses = addresses;

            return View();
        }
    }
}