using AutoMapper;
using BL.Contract;
using BL.Dtos;
using Domain;
using FoodDeliverySystem.Areas.admin.ViewModels;
using FoodDeliverySystem.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DriverController : Controller
    {
        private readonly IDriver _driver;
        private readonly IMapper _mapper;

        public DriverController(IDriver driver, IMapper mapper)
        {
            _driver = driver;
            _mapper = mapper;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index()
        {
            try
            {
                var drivers = await _driver.GetAllWithImagesAsync();
                return View(drivers);
            }
            catch
            {
                throw; // MVC global error handler
            }
        }

        // ================= EDIT (GET) =================
        public async Task<IActionResult> Edit(Guid? id)
        {
            try
            {
                if (!id.HasValue)
                    return View(new DriverCreateVM());

                var dto = await _driver.GetForEditAsync(id.Value);

                if (dto == null)
                    return RedirectToAction("Index", "Error",
                        new { message = "Driver not found" });

                var vm = _mapper.Map<DriverCreateVM>(dto);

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
        public async Task<IActionResult> Save(DriverCreateVM vm)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View("Edit", vm);

                var dto = _mapper.Map<DriverDto>(vm);

                await _driver.SaveAsync(dto, vm.ImageFile);

                return RedirectToAction("Index");
            }
            catch
            {
                throw;
            }
        }

        // ================= SOFT DELETE =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid? id)
        {
            try
            {
                if (!id.HasValue)
                    return RedirectToAction("Index", "Error",
                        new { message = "Invalid Driver ID" });

                var result = await _driver.ChangeStatusAsync(id.Value, RecordStatus.Deleted);

                if (!result)
                    return RedirectToAction("Index", "Error",
                        new { message = "Driver not found or already deleted" });

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }
    }
}