using AutoMapper;
using BL.Contract;
using BL.Dtos;
using FoodDeliverySystem.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategory _category;
        private readonly IMapper _mapper;

        public CategoryController(ICategory category, IMapper mapper)
        {
            _category = category;
            _mapper = mapper;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index()
        {
            try
            {
                var categories = await _category.GetAllWithImagesAsync();
                return View(categories);
            }
            catch
            {
                throw;
            }
        }

        // ================= EDIT (GET) =================
        public async Task<IActionResult> Edit(Guid? id)
        {
            try
            {
                if (!id.HasValue)
                    return View(new CategoryCreateVM());

                var dto = await _category.GetForEditAsync(id.Value);

                if (dto is null)
                    return RedirectToAction("Index", "Error",
                        new { message = "Category not found" });

                var vm = _mapper.Map<CategoryCreateVM>(dto);

                return View(vm);
            }
            catch
            {
                throw;
            }
        }

        // ================= SAVE =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(CategoryCreateVM vm)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View("Edit", vm);

                var dto = _mapper.Map<CategoryDto>(vm);

                var result = await _category.SaveAsync(dto, vm.ImageFile);

                if (result == Guid.Empty)
                    return RedirectToAction("Index", "Error",
                        new { message = "Failed to save category (duplicate or invalid data)" });

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }

        // ================= DELETE =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid? id)
        {
            try
            {
                if (!id.HasValue)
                    return RedirectToAction("Index", "Error",
                        new { message = "Invalid Category ID" });

                await _category.DeleteAsync(id.Value);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }
    }
}