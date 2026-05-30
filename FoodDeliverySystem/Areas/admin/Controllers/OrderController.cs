using AutoMapper;
using BL.Contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using FoodDeliverySystem.Areas.admin.ViewModels;

namespace FoodDeliverySystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class OrderController : Controller
    {
        private readonly Iorder _orderService;
        private readonly IDriver _driverService;
        private readonly IMapper _mapper;

        public OrderController(Iorder orderService, IDriver driverService, IMapper mapper)
        {
            _orderService = orderService;
            _driverService = driverService;
            _mapper = mapper;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index()
        {
            try
            {
                var orders = await _orderService.GetOrdersAsync();
                return View(orders);
            }
            catch
            {
                throw;
            }
        }

        // ================= DETAILS =================
        public async Task<IActionResult> Details(Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    throw new Exception("Order Id is required");

                var order = await _orderService.GetOrderDetailsAsync(id);

                if (order == null)
                    throw new Exception("Order not found");

                return View(order);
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
                if (!id.HasValue || id == Guid.Empty)
                    throw new Exception("Order Id is required");

                var order = await _orderService.GetOrderDetailsAsync(id.Value);

                if (order == null)
                    throw new Exception("Order not found");

                var vm = new OrderDriverAssignmentVM
                {
                    Id = order.Id,
                    DriverId = order.DriverId,

                    FirstName = order.FirstName,
                    LastName = order.LastName,
                    Phone = order.Phone,

                    RestaurantAname = order.RestaurantAname,
                    FullAaddress = order.FullAaddress,

                    Latitude = order.Latitude,
                    Longitude = order.Longitude,

                    CreatedDate = order.CreatedDate
                };

                await LoadDrivers(vm);

                return View(vm);
            }
            catch
            {
                throw;
            }
        }

        // ================= SAVE DRIVER =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(OrderDriverAssignmentVM vm)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    await LoadDrivers(vm);
                    return View("Edit", vm);
                }

                var order = await _orderService.GetByIdAsync(vm.Id.Value);

                if (order == null)
                    throw new Exception("Order not found");

                order.DriverId = vm.DriverId;

                await _orderService.UpdateAsync(order);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }

        // ================= DELETE (SOFT CANCEL) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    throw new Exception("Order Id is required");

                await _orderService.CancelOrderAsync(id);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }

        // ================= ORDER ACTIONS (NEW STATUS FLOW) =================

        [HttpPost]
        public async Task<IActionResult> Accept(Guid id)
        {
            try
            {
                await _orderService.AcceptOrderAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> StartPreparing(Guid id)
        {
            try
            {
                await _orderService.StartPreparingAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> MarkReady(Guid id)
        {
            try
            {
                await _orderService.MarkReadyAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> Dispatch(Guid id)
        {
            try
            {
                await _orderService.DispatchAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> Deliver(Guid id)
        {
            try
            {
                await _orderService.DeliverAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(Guid id)
        {
            try
            {
                await _orderService.CancelOrderAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }

        // ================= LOAD DRIVERS =================
        private async Task LoadDrivers(OrderDriverAssignmentVM vm)
        {
            try
            {
                var drivers = await _driverService.GetAllAsync();

                vm.Drivers = drivers.Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.DriverAname
                }).ToList();
            }
            catch
            {
                throw;
            }
        }
    }
}