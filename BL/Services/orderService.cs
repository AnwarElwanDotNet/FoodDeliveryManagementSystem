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
        private readonly ITableRepository<TbMenuItem> _menuItemRepo;
        private readonly ITableRepository<TbOrderItem> _orderItemRepo;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        public OrderService(
            ITableRepository<TbOrder> repo,
            IMapper mapper,
            IViewRepository<VwOrder> viewRepository,
            IUserService userService,
            ITableRepository<TbMenuItem> menuItemRepo,
            ITableRepository<TbOrderItem> orderItemRepo
        ) : base(repo, mapper, userService)
        {
            _viewRepository = viewRepository;
            _repo = repo;
            _menuItemRepo = menuItemRepo;
            _orderItemRepo = orderItemRepo;
            _userService = userService;
            _mapper = mapper;
        }

        public async Task<List<OrderSummaryDto>> GetOrdersAsync()
        {
            return await _viewRepository.GetTable()
                .OrderByDescending(x => x.CreatedDate)
                .Select(o => new OrderSummaryDto
                {
                    Id = o.Id,
                    CustomerName = $"{o.FirstName} {o.LastName}",
                    RestaurantName = o.RestaurantAname,
                    TotalPrice = o.TotalPrice,
                    CurrentState = o.Status.ToString(),
                    CreatedDate = o.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<List<OrderSummaryDto>> GetOrdersByRestaurantAsync(Guid restaurantId)
        {
            var allowedStatuses = new[]
            {
        OrderStatus.Pending,
        OrderStatus.Accepted,
        OrderStatus.Preparing,
        OrderStatus.Ready,
        OrderStatus.OnTheWay,
        OrderStatus.Delivered,
        OrderStatus.Cancelled,
        OrderStatus.Rejected
    };

            var orders = await _viewRepository.GetTable()
                .Where(o => o.RestaurantId == restaurantId
                         && o.CurrentState == (int)RecordStatus.Active
                         && allowedStatuses.Contains(o.Status)) 
                .OrderByDescending(o => o.CreatedDate)
                .Select(o => new OrderSummaryDto
                {
                    Id = o.Id,
                    CustomerName = $"{o.FirstName} {o.LastName}",
                    RestaurantName = o.RestaurantAname,
                    TotalPrice = o.TotalPrice,
                    CurrentState = o.Status.ToString(),
                    Status = o.Status,
                    CreatedDate = o.CreatedDate
                })
                .ToListAsync();

            return orders;
        }

        public async Task<OrderDetailsDto?> GetOrderDetailsAsync(Guid id)
        {
            var order = await _repo.GetTable()
                .AsNoTracking()
                .Include(o => o.TbRestaurant)
                .Include(o => o.TbDriver)
                .Include(o => o.TbAddress)
                .Include(o => o.TbOrderItem)
                    .ThenInclude(i => i.TbMenuItem)
                .Include(o => o.TbPayment)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return null;

            var orderVm = await _viewRepository.GetByIdAsync(id);
            var payment = order.TbPayment?.FirstOrDefault();

            return new OrderDetailsDto
            {
                Id = order.Id,
                FirstName = orderVm?.FirstName,
                LastName = orderVm?.LastName,
                Phone = orderVm?.Phone,
                Email = orderVm?.Email,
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
                Status = order.Status,
                PaymentMethod = payment?.PaymentMethod ?? "Cash on Delivery",
                PaymentStatus = "Pending",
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
                    .ToList() ?? new List<OrderItemDto>()
            };
        }
        public Task AcceptOrderAsync(Guid id) => ChangeStatusAsync(id, OrderStatus.Accepted);
        public Task StartPreparingAsync(Guid id) => ChangeStatusAsync(id, OrderStatus.Preparing);
        public Task MarkReadyAsync(Guid id) => ChangeStatusAsync(id, OrderStatus.Ready);
        public Task DispatchAsync(Guid id) => ChangeStatusAsync(id, OrderStatus.OnTheWay);
        public Task DeliverAsync(Guid id) => ChangeStatusAsync(id, OrderStatus.Delivered);
        public Task RejectOrderAsync(Guid id) => ChangeStatusAsync(id, OrderStatus.Rejected);

        public async Task CancelOrderAsync(Guid id)
        {
            var order = await _repo.GetTable().FirstOrDefaultAsync(x => x.Id == id);
            if (order == null) throw new KeyNotFoundException("Order not found");

            await ChangeStatusAsync(id, OrderStatus.Cancelled);
        }

        private async Task ChangeStatusAsync(Guid id, OrderStatus newStatus)
        {
            var order = await _repo.GetTable().FirstOrDefaultAsync(x => x.Id == id);
            if (order == null) throw new KeyNotFoundException("Order not found");

            if (order.Status == newStatus) return;

            if (!OrderWorkflow.AllowedTransitions.TryGetValue(order.Status, out var allowed) || !allowed.Contains(newStatus))
                throw new InvalidOperationException($"Invalid status transition: {order.Status} → {newStatus}");

            order.Status = newStatus;
            ApplyStatusTimestamp(order, newStatus);
            await _repo.UpdateAsync(order);
        }

        private static void ApplyStatusTimestamp(TbOrder order, OrderStatus status)
        {
            switch (status)
            {
                case OrderStatus.Accepted: order.AcceptedAt = DateTime.UtcNow; break;
                case OrderStatus.Preparing: order.PreparingAt = DateTime.UtcNow; break;
                case OrderStatus.OnTheWay: order.PickedUpAt = DateTime.UtcNow; break;
                case OrderStatus.Delivered: order.DeliveredAt = DateTime.UtcNow; break;
            }
        }

        public async Task<OrderResponseDto> CreateOrderAsync(Guid userId, Guid addressId, CreateOrderDto dto)
        {
            if (userId == Guid.Empty || addressId == Guid.Empty || dto?.Items == null || !dto.Items.Any())
                throw new ArgumentException("Invalid order data.");

            var menuItemIds = dto.Items.Select(i => i.MenuItemId).Distinct().ToList();
            var menuItemsEntities = await _menuItemRepo.GetTable()
                .AsNoTracking()
                .Where(m => menuItemIds.Contains(m.Id))
                .ToListAsync();

            var firstItem = menuItemsEntities.FirstOrDefault(m => m.Id == dto.Items.First().MenuItemId);
            if (firstItem == null) throw new KeyNotFoundException("Menu item not found.");

            decimal subtotal = dto.Items.Sum(item => item.Price * item.Quantity);
            decimal deliveryFee = subtotal > 200 ? 0 : 30;

            var order = new TbOrder
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                RestaurantId = firstItem.RestaurantId,
                AddressId = addressId,
                SubTotal = subtotal,
                DeliveryFee = deliveryFee,
                TotalPrice = subtotal + deliveryFee,
                Status = OrderStatus.Pending,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = userId,
                CurrentState = (int)RecordStatus.Active
            };

            await _repo.AddAsync(order, _userService.GetLoggedInUser());

            foreach (var item in dto.Items)
            {
                var menuItem = menuItemsEntities.FirstOrDefault(m => m.Id == item.MenuItemId);
                await _orderItemRepo.AddAsync(new TbOrderItem
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    MenuItemId = item.MenuItemId,
                    MenuItemAname = menuItem?.MenuItemAname ?? "",
                    MenuItemEname = menuItem?.MenuItemEname ?? "",
                    PriceAtTime = item.Price,
                    Quantity = item.Quantity,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = userId,
                    CurrentState = (int)RecordStatus.Active,
                    OptionsSnapshot = item.OptionIds != null ? string.Join(", ", item.OptionIds) : null
                }, userId);
            }

            return new OrderResponseDto
            {
                Id = order.Id,
                Total = order.TotalPrice,
                Status = "Pending",
                PaymentStatus = "Pending",
                CreatedDate = order.CreatedDate
            };
        }

        public async Task<List<OrderSummaryDto>> GetUserOrdersAsync(Guid userId)
        {
            var orders = await _repo.GetListAsync(o => o.UserId == userId
                                               && o.CurrentState == (int)RecordStatus.Active
                                               && o.Status != OrderStatus.Cancelled);

            return orders.Select(o => new OrderSummaryDto
            {
                Id = o.Id,
                CustomerName = "",
                RestaurantName = "",
                TotalPrice = o.TotalPrice,
                CurrentState = o.Status.ToString(),
                CreatedDate = o.CreatedDate
            }).ToList();
        }

        public async Task<bool> UpdateOrderStatusAsync(Guid orderId, string status)
        {
            var order = await _repo.GetByIdAsync(orderId);
            if (order == null || order.CurrentState == (int)RecordStatus.Deleted) return false;

            if (!Enum.TryParse<OrderStatus>(status, true, out var newStatus)) return false;

            await ChangeStatusAsync(orderId, newStatus);
            return true;
        }

        public async Task<List<OrderItemDto>> GetOrderItemsAsync(Guid orderId)
        {
            var items = await _orderItemRepo.GetListAsync(o => o.OrderId == orderId);
            return items?.Select(i => new OrderItemDto
            {
                Id = i.Id,
                OrderId = i.OrderId,
                MenuItemId = i.MenuItemId,
                MenuItemAname = i.MenuItemAname,
                MenuItemEname = i.MenuItemEname,
                PriceAtTime = i.PriceAtTime,
                Quantity = i.Quantity,
                OptionsSnapshot = i.OptionsSnapshot
            }).ToList() ?? new List<OrderItemDto>();
        }

        public async Task<List<OrderSummaryDto>> GetOrdersByStatusAsync()
        {
            var orders = await _viewRepository.GetTable()
                .Where(o => o.Status == OrderStatus.Preparing && o.CurrentState == (int)RecordStatus.Active)
                .OrderByDescending(o => o.CreatedDate)
                .Select(o => new OrderSummaryDto
                {
                    Id = o.Id,
                    CustomerName = o.DriverEname,
                    RestaurantName = o.RestaurantAname,
                    TotalPrice = o.TotalPrice,
                    CurrentState = o.Status.ToString(),
                    Status = o.Status,
                    CreatedDate = o.CreatedDate
                })
                .ToListAsync();

            return orders;
        }

        public async Task<bool> AssignDriverToOrderAsync(Guid orderId, Guid driverId)
        {
            var order = await _repo.GetByIdAsync(orderId);

            if (order == null || order.CurrentState == (int)RecordStatus.Deleted)
                return false;

            order.DriverId = driverId;

            // order.Status = OrderStatus.Ready; 

            // 3. نحفظ التعديلات في الداتابيز
            await _repo.UpdateAsync(order);

            return true;
        }


        public async Task<List<DriverOrderDto>> GetActiveOrdersByDriverAsync(Guid driverId)
        {
            var orders = await _viewRepository.GetTable()
                .Where(o => o.DriverId == driverId
                         && o.CurrentState == (int)RecordStatus.Active
                         && o.Status != OrderStatus.Delivered
                         && o.Status != OrderStatus.Cancelled)
                .OrderByDescending(o => o.CreatedDate)
                .Select(o => new DriverOrderDto
                {
                    Id = o.Id,
                    CustomerName = $"{o.FirstName} {o.LastName}",
                    CustomerPhone = o.Phone ?? "",
                    RestaurantName = o.RestaurantAname ?? o.RestaurantEname ?? "",
                    FullAddress = o.FullAaddress ?? o.FullEaddress ?? "",
                    TotalPrice = o.TotalPrice,
                    Status = o.Status.ToString(),
                    CreatedDate = o.CreatedDate
                })
                .ToListAsync();

            return orders;
        }

        public async Task UpdateStatusAsync(Guid orderId, int statusId)
        {
            var newStatus = (OrderStatus)statusId;

            await ChangeStatusAsync(orderId, newStatus);
        }

        public async Task<int> GetTodayOrdersCountAsync()
        {
            var today = DateTime.UtcNow.Date;

            var count = await _repo.GetTable()
                .Where(o => o.CreatedDate >= today
                         && o.CurrentState == (int)RecordStatus.Active)
                .CountAsync();

            return count;
        }

        public async Task<decimal> GetTodayRevenueAsync()
        {
            var today = DateTime.UtcNow.Date;

            var revenue = await _repo.GetTable()
                .Where(o => o.CreatedDate >= today
                         && o.CurrentState == (int)RecordStatus.Active
                         && o.Status != OrderStatus.Cancelled
                         && o.Status != OrderStatus.Rejected)
                .SumAsync(o => o.TotalPrice);

            return revenue;
        }

        public async Task<int> GetActiveOrdersCountAsync()
        {
            var count = await _repo.GetTable()
                .Where(o => o.CurrentState == (int)RecordStatus.Active
                         && o.Status != OrderStatus.Delivered
                         && o.Status != OrderStatus.Cancelled
                         && o.Status != OrderStatus.Rejected)
                .CountAsync();

            return count;
        }

        public async Task<int> GetDeliveredOrdersCountAsync()
        {
            var count = await _repo.GetTable()
                .Where(o => o.CurrentState == (int)RecordStatus.Active
                         && o.Status == OrderStatus.Delivered)
                .CountAsync();

            return count;
        }

        public async Task<IEnumerable<VwOrder>> GetRecentOrdersAsync(int count = 5)
        {
            var recentOrders = await _viewRepository.GetTable()
                .Where(o => o.CurrentState == (int)RecordStatus.Active)
                .OrderByDescending(o => o.CreatedDate)
                .Take(count)
                .ToListAsync();

            return recentOrders;
        }


        public async Task<SalesChartDto> GetSalesStatisticsAsync(int days)
        {
            var startDate = DateTime.UtcNow.AddDays(-days);

            var orders = await _repo.GetTable()
                .Where(o => o.CreatedDate >= startDate && o.CurrentState == (int)RecordStatus.Active)
                .ToListAsync();

            var groupedData = orders
                .GroupBy(o => o.CreatedDate.Date)
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    Date = g.Key.ToString("dd MMM"),
                    Revenue = g.Sum(o => o.TotalPrice),
                    Count = g.Count()
                }).ToList();

            return new SalesChartDto
            {
                Labels = groupedData.Select(d => d.Date).ToList(),
                RevenueData = groupedData.Select(d => d.Revenue).ToList(),
                SalesCountData = groupedData.Select(d => d.Count).ToList(),
                TotalRevenue = orders.Sum(o => o.TotalPrice),
                TotalOrders = orders.Count()
            };
        }
    }
}