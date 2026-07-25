using AutoMapper;
using BL.Contract;
using BL.Dtos;
using Domain;
using FoodDeliverySystem.Areas.admin.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Areas.admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Restaurant")]
    public class RestaurantController : Controller
    {
        private readonly IRestaurant _restaurant;
        private readonly IMapper _mapper;
        private readonly Iorder _orderService;
        public RestaurantController(IRestaurant restaurant, IMapper mapper, Iorder orderService)
        {
            _restaurant = restaurant;
            _mapper = mapper;
            _orderService = orderService;
        }
        public async Task<IActionResult> Index()
        {
            try
            {
                var restaurant = await _restaurant.GetAllWithImagesAsync();
                return View(restaurant);
            }
            catch
            {
                throw;
            }
          
        }


        // ================= EDIT (GET) =================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(Guid? id)
        {
            try
            {
                if (!id.HasValue)
                    return View(new RestaurantCreateVM());

                var dto = await _restaurant.GetForEditAsync(id.Value);

                if (dto == null)
                    return RedirectToAction("Index", "Error",
                        new { message = "Restaurant not found" });

                var vm = _mapper.Map<RestaurantCreateVM>(dto);

                return View(vm);
            }
            catch
            {
                throw;
            }
        }


        // ================= RESTAURANT ORDERS =================
        [Authorize(Roles = "Admin,Restaurant")]
        public async Task<IActionResult> RestaurantOrders(Guid restaurantId)
        {
            try
            {
                var orders = await _orderService.GetOrdersByRestaurantAsync(restaurantId);

                ViewBag.RestaurantId = restaurantId;

                return View(orders);
            }
            catch
            {
                throw;
            }
        }

        // ================= SAVE =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Save(RestaurantCreateVM vm)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View("Edit", vm);

                var dto = _mapper.Map<RestaurantDto>(vm);

                await _restaurant.SaveAsync(dto, vm.ImageFile);

                return RedirectToAction("Index");
            }
            catch
            {
                throw;
            }
        }


        // ================= SOFT DELETE =================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid? id)
        {
            try
            {
                if (!id.HasValue)
                    return RedirectToAction("Index", "Error",
                        new { message = "Invalid Restaurant ID" });

                var result = await _restaurant.ChangeStatusAsync(id.Value, RecordStatus.Deleted);

                if (!result)
                    return RedirectToAction("Index", "Error",
                        new { message = "Restaurant not found or already deleted" });

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }

    }
}
