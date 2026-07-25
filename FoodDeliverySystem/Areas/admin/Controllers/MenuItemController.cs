using BL.Contract;
using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FoodDeliverySystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Restaurant")]
    public class MenuItemController : Controller
    {
        private readonly IMenuItem _menuItem;
        private readonly ICategory _category;
        private readonly IRestaurant _restaurant;
        private readonly IOption _option;

        public MenuItemController(
            IMenuItem menuItem,
            ICategory category,
            IRestaurant restaurant,
            IOption option)
        {
            _menuItem = menuItem ?? throw new Exception("MenuItem service is null");
            _category = category ?? throw new Exception("Category service is null");
            _restaurant = restaurant ?? throw new Exception("Restaurant service is null");
            _option = option ?? throw new Exception("Option service is null");
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var data = await _menuItem.GetAllWithImagesAsync()
                    ?? throw new Exception("No data returned from service");

                return View(data);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            try
            {
                await LoadDropdowns();

                // CREATE
                if (!id.HasValue)
                {
                    var allOptions = await _option.GetAllAsync();

                    return View(new MenuItemDto
                    {
                        Options = allOptions.Select(o => new MenuItemOptionDto
                        {
                            OptionId = o.Id,
                            OptionAname = o.Name,
                            OptionEname = o.Name,
                            ExtraPrice = 0,
                            IsSelected = false
                        }).ToList()
                    });
                }

                // EDIT
                var dto = await _menuItem.GetForEditAsync(id.Value);

                if (dto == null)
                    throw new Exception("Menu Item not found");

                return View(dto);
            }
            catch
            {
                throw;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(MenuItemDto dto, IFormFile? ImageFile)
        {
            try
            {
                if (dto == null)
                    throw new Exception("DTO is null");

                await LoadDropdowns();

                if (!ModelState.IsValid)
                    throw new Exception("ModelState is invalid");

                var id = await _menuItem.SaveAsync(dto, ImageFile);

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid? id)
        {
            try
            {
                if (!id.HasValue)
                    throw new Exception("Invalid ID");

                var result = await _menuItem.ChangeStatusAsync(id.Value, RecordStatus.Deleted);

                if (!result)
                    throw new Exception("Delete failed - item not found");

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                throw; 
            }
        }

        private async Task LoadDropdowns()
        {
            var categories = await _category.GetAllAsync()
                ?? throw new Exception("Categories not loaded");

            var restaurants = await _restaurant.GetAllAsync()
                ?? throw new Exception("Restaurants not loaded");

            ViewBag.Categories = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.CategoryAname
            }).ToList();

            ViewBag.Restaurants = restaurants.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.RestaurantAname
            }).ToList();
        }
    }
}