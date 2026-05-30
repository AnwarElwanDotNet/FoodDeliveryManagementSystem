using BL.Contract;
using BL.Services;
using Domain;
using FoodDeliverySystem.Areas.admin.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliverySystem.Areas.admin.Controllers
{
    [Area("Admin")]
    public class PaymentController : Controller
    {
        private readonly IPayment _payment;

        public PaymentController(IPayment payment)
        {
            _payment = payment;
        }

        // =========================
        // INDEX
        // =========================
        public async Task<IActionResult> Index()
        {
            try
            {
                var payments = await _payment.GetAllPayments();
                return View(payments);
            }
            catch
            {
                throw;
            }
          
        }

        // =========================
        // EDIT (GET)
        // =========================
        public async Task<IActionResult> Edit(Guid id)
        {
            try
            {

            
            var payments = await _payment.GetAllPayments();

            var payment = payments.FirstOrDefault(x => x.Id == id);

            if (payment == null)
                throw new Exception("Payment not found");

            var vm = new PaymentEditVm
            {
                Id = payment.Id,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod,
                CreatedDate = payment.CreatedDate,

                SubTotal = payment.SubTotal,
                DeliveryFee = payment.DeliveryFee,
                TotalPrice = payment.TotalPrice,

                AcceptedAt = payment.AcceptedAt,
                PreparingAt = payment.PreparingAt,
                PickedUpAt = payment.PickedUpAt,
                DeliveredAt = payment.DeliveredAt,

                Latitude = payment.Latitude,
                Longitude = payment.Longitude,
                AddressId = payment.AddressId,

                UserId = payment.UserId,
                FirstName = payment.FirstName,
                LastName = payment.LastName,
                Phone = payment.Phone,
                UserName = payment.UserName,
                Email = payment.Email,

                RestaurantId = payment.RestaurantId,
                RestaurantAname = payment.RestaurantAname,
                RestaurantEname = payment.RestaurantEname,

                DriverId = payment.DriverId,
                DriverAname = payment.DriverAname,
                DriverEname = payment.DriverEname,

                CurrentState = (PaymentStatus)payment.CurrentState
            };

            return View(vm);
            }
            catch
            {
                throw;
            }
        }

        // =========================
        // EDIT (POST / SAVE)
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(PaymentEditVm vm)
        {
            try
            {

            
            if (!ModelState.IsValid)
                return View(vm);

            var entity = await _payment.GetByIdAsync(vm.Id);

            if (entity == null)
                throw new Exception("Payment not found");

            // ONLY STATUS UPDATE
            entity.CurrentState = (int)vm.CurrentState;

            await _payment.UpdateAsync(entity);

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
                    throw new Exception("Payment Id is required");

                var payment = await _payment.GetByIdAsync(id);

                if (payment == null)
                    throw new Exception("Payment not found");

                await _payment.ChangeStatus(id, RecordStatus.Deleted); // soft delete

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }

    }
}