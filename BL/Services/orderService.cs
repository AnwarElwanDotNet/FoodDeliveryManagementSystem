using AutoMapper;
using BL.Contract;
using BL.Dtos;
using BL.Rules;
using DAL.Contracts;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace BL.Services
{
    public class OrderService : BaseService<TbOrder, OrderDto>, Iorder
    {
        private readonly IViewRepository<VwOrder> _viewRepository;
        private readonly ITableRepository<TbOrder> _repo;

        public OrderService(
            ITableRepository<TbOrder> repo,
            IMapper mapper,
            IViewRepository<VwOrder> viewRepository,IUserService userService)
            : base(repo, mapper, userService)
        {
            _viewRepository = viewRepository;
            _repo = repo;
        }

        // =========================
        // SUMMARY (OPTIMIZED)
        // =========================
        public async Task<List<OrderSummaryDto>> GetOrdersAsync()
        {
            var data = await _viewRepository.GetAllAsync();

            return data
                .OrderByDescending(x => x.CreatedDate)
                .Select(o => new OrderSummaryDto
                {
                    Id = o.Id,
                    CustomerName = $"{o.FirstName} {o.LastName}",
                    RestaurantName = o.RestaurantAname,
                    TotalPrice = o.TotalPrice,
                    CurrentState = o.CurrentState.ToString(),
                    CreatedDate = o.CreatedDate
                })
                .ToList();
        }

        // =========================
        // DETAILS (OPTIMIZED)
        // =========================
        public async Task<OrderDetailsDto?> GetOrderDetailsAsync(Guid id)
        {
            var order = await _repo.GetTable()
                .AsNoTracking()
                .Include(o => o.TbRestaurant)
                .Include(o => o.TbDriver)
                .Include(o => o.TbAddress)
                .Include(o => o.TbOrderItem)
                    .ThenInclude(i => i.TbMenuItem)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return null;

            // view ONLY for lightweight user info (no extra query logic needed)
            var orderVm = await _viewRepository.GetByIdAsync(id);

            return new OrderDetailsDto
            {
                Id = order.Id,

                FirstName = orderVm.FirstName,
                LastName = orderVm.LastName,
                Phone = orderVm.Phone,
                Email = orderVm.Email,

                UserId = order.UserId,
                RestaurantId = order.RestaurantId,
                DriverId = order.DriverId,
                AddressId = order.AddressId,

                Latitude = order.Latitude,
                Longitude = order.Longitude,

                SubTotal = order.SubTotal,
                DeliveryFee = order.DeliveryFee,
                TotalPrice = order.TotalPrice,

                AcceptedAt = order.AcceptedAt,
                PreparingAt = order.PreparingAt,
                PickedUpAt = order.PickedUpAt,
                DeliveredAt = order.DeliveredAt,

                CreatedDate = order.CreatedDate,

                RestaurantAname = order.TbRestaurant?.RestaurantAname,
                RestaurantEname = order.TbRestaurant?.RestaurantEname,

                DriverAname = order.TbDriver?.DriverAname,
                DriverEname = order.TbDriver?.DriverEname,

                FullAaddress = order.TbAddress?.FullAaddress,
                FullEaddress = order.TbAddress?.FullEaddress,

                Items = order.TbOrderItem?
                    .Select(i => new OrderItemDto
                    {
                        Id = i.Id,
                        OrderId = i.OrderId,
                        MenuItemId = i.MenuItemId,

                        MenuItemAname = i.MenuItemAname,
                        MenuItemEname = i.MenuItemEname,

                        PriceAtTime = i.PriceAtTime,
                        Quantity = i.Quantity,

                        OptionsSnapshot = i.OptionsSnapshot
                    })
                    .ToList()
                    ?? new List<OrderItemDto>()
            };
        }

        // =========================
        // PUBLIC STATUS METHODS
        // =========================
        public Task AcceptOrderAsync(Guid id) =>
            ChangeStatusAsync(id, OrderStatus.Accepted);

        public Task StartPreparingAsync(Guid id) =>
            ChangeStatusAsync(id, OrderStatus.Preparing);

        public Task MarkReadyAsync(Guid id) =>
            ChangeStatusAsync(id, OrderStatus.Ready);

        public Task DispatchAsync(Guid id) =>
            ChangeStatusAsync(id, OrderStatus.OnTheWay);

        public Task DeliverAsync(Guid id) =>
            ChangeStatusAsync(id, OrderStatus.Delivered);

        public Task CancelOrderAsync(Guid id) =>
            ChangeStatusAsync(id, OrderStatus.Cancelled);

        // =========================
        // CORE BUSINESS ENGINE (FIXED)
        // =========================
        private async Task ChangeStatusAsync(Guid id, OrderStatus newStatus)
        {
            var order = await _repo.GetTable()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (order == null)
                throw new KeyNotFoundException("Order not found");

            // 1. prevent redundant update
            if (order.Status == newStatus)
                return;

            // 2. validate workflow transition
            if (!OrderWorkflow.AllowedTransitions.TryGetValue(order.Status, out var allowed) ||
                !allowed.Contains(newStatus))
            {
                throw new InvalidOperationException(
                    $"Invalid status transition: {order.Status} → {newStatus}");
            }

            // 3. apply status
            order.Status = newStatus;

            // 4. timestamp rules (business logic isolated)
            ApplyStatusTimestamp(order, newStatus);

            await _repo.UpdateAsync(order);
        }

        // =========================
        // BUSINESS RULES CLEAN SEPARATION
        // =========================
        private static void ApplyStatusTimestamp(TbOrder order, OrderStatus status)
        {
            switch (status)
            {
                case OrderStatus.Accepted:
                    order.AcceptedAt = DateTime.UtcNow;
                    break;

                case OrderStatus.Preparing:
                    order.PreparingAt = DateTime.UtcNow;
                    break;

                case OrderStatus.OnTheWay:
                    order.PickedUpAt = DateTime.UtcNow;
                    break;

                case OrderStatus.Delivered:
                    order.DeliveredAt = DateTime.UtcNow;
                    break;
            }
        }
    }
}