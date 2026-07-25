using BL.Contract;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] //
    public class AddressController : Controller
    {
        private readonly IAddress _address;

        public AddressController(IAddress address)
        {
            _address = address;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index()
        {
            try
            {
                var addresses = await _address.GetAllAddress();
                return View(addresses);
            }
            catch
            {
                throw;
            }
        }

        // ================= DELETE =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    throw new Exception("Invalid Address ID");

                var result = await _address.DeleteAddress(id);

                if (result != DeleteAddressResult.Success)
                    throw new Exception("Failed to delete address");

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }
    }
}