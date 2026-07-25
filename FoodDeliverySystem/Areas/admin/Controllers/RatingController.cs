using BL.Contract;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Areas.admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class RatingController : Controller
    {
        private readonly IRating _rating;

        public RatingController(IRating rating)
        {
            _rating = rating;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var ratings = await _rating.GetAllRating();
                return View(ratings);
            }
            catch
            {
                throw;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    throw new Exception("Rating Id is required");

                var rating = await _rating.GetByIdAsync(id);

                if (rating == null)
                    throw new Exception("Rating not found");

                rating.IsAllowed = true;

                await _rating.UpdateAsync(rating);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    throw new Exception("Rating Id is required");

                var rating = await _rating.GetByIdAsync(id);

                if (rating == null)
                    throw new Exception("Rating not found");

                rating.IsAllowed = false;

                await _rating.UpdateAsync(rating);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    throw new Exception("Rating Id is required");

                var rating = await _rating.GetByIdAsync(id);

                if (rating == null)
                    throw new Exception("Rating not found");

                await _rating.ChangeStatusAsync(id, RecordStatus.Deleted); // soft delete

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }
    }
}
