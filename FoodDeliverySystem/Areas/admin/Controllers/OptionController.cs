using AutoMapper;
using BL.Contract;
using BL.Dtos;
using Domain;
using FoodDeliverySystem.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Restaurant")]
    public class OptionController : Controller
    {
        private readonly IOption _option;
        private readonly IMapper _mapper;

        public OptionController(IOption option, IMapper mapper)
        {
            _option = option;
            _mapper = mapper;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index()
        {
            try
            {
                var options = await _option.GetAllAsync();
                return View(options);
            }
            catch
            {
                throw;
            }
        }

        // ================= EDIT =================
        public async Task<IActionResult> Edit(Guid? id)
        {
            try
            {
                if (!id.HasValue)
                    return View(new OptionDto());

                var dto = await _option.GetByIdAsync(id.Value);

                if (dto == null)
                    throw new Exception("Option not found");

                return View(dto);
            }
            catch
            {
                throw;
            }
        }

        // ================= SAVE =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(OptionDto optionDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View("Edit", optionDto);

                await _option.SaveAsync(optionDto);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }

        // ================= DELETE =================
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    throw new Exception("Invalid Option ID");

                await _option.DeleteAsync(id);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }
    }
}