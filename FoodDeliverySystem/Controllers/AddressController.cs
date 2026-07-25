using AutoMapper;
using BL.Contract;
using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Controllers
{
    [Authorize]
    public class AddressController : Controller
    {
        private readonly IAddress _address;
        private readonly ITranslationService _translationService;
        private readonly IUserService _userService;

        public AddressController(IAddress address, ITranslationService translationService, IUserService userService)
        {
            _address = address;
            _translationService = translationService;
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userService.GetLoggedInUser();
            var addresses = await _address.GetUserAddressListAsync(userId);
            return View(addresses);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            try
            {
                if (!id.HasValue)
                    return View(new AddressDto());

                var dto = await _address.GetByIdAsync(id.Value);

                if (dto == null)
                    return RedirectToAction("Index", "Error",
                        new { message = "Address not found" });

                return View(dto);
            }
            catch
            {
                throw;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(AddressDto address)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View("Edit", address);
                }

                address.FullEaddress =
                    await _translationService.TranslateToEnglishAsync(address.FullAaddress);

                await _address.addAddress(address);

                return RedirectToAction(nameof(Index));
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
                        new { message = "Invalid Address ID" });

                var result = await _address.ChangeStatusAsync(id.Value, RecordStatus.Deleted);

                if (!result)
                    return RedirectToAction("Index", "Error",
                        new { message = "Address not found or already deleted" });

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }
    }
}