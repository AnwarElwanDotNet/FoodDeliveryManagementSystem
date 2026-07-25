using BL.Dtos;
using Domain;
using Stripe.Climate;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contract
{
    public interface Iorder : IBaseService<TbOrder, OrderDto>
    {
        Task<List<OrderSummaryDto>> GetOrdersAsync();
        Task<OrderDetailsDto?> GetOrderDetailsAsync(Guid id);

        Task AcceptOrderAsync(Guid id);

        Task StartPreparingAsync(Guid id);

        Task MarkReadyAsync(Guid id);

        Task DispatchAsync(Guid id);

        Task DeliverAsync(Guid id);

        Task CancelOrderAsync(Guid id);
        Task RejectOrderAsync(Guid id);

        Task<OrderResponseDto> CreateOrderAsync(Guid userId, Guid addressId, CreateOrderDto dto);
        Task<List<OrderSummaryDto>> GetUserOrdersAsync(Guid userId);
        Task<bool> UpdateOrderStatusAsync(Guid orderId, string status);

    
        Task<List<OrderItemDto>> GetOrderItemsAsync(Guid orderId);
        Task<List<OrderSummaryDto>> GetOrdersByRestaurantAsync(Guid restaurantId);
        Task<List<OrderSummaryDto>> GetOrdersByStatusAsync();

        Task<bool> AssignDriverToOrderAsync(Guid orderId, Guid driverId);

        Task<List<DriverOrderDto>> GetActiveOrdersByDriverAsync(Guid driverId);
        Task UpdateStatusAsync(Guid orderId, int statusId);
        Task<int> GetTodayOrdersCountAsync();

        Task<decimal> GetTodayRevenueAsync();
        Task<int> GetActiveOrdersCountAsync(); 
        Task<int> GetDeliveredOrdersCountAsync(); 

        Task<IEnumerable<VwOrder>> GetRecentOrdersAsync(int count = 5);

        Task<SalesChartDto> GetSalesStatisticsAsync(int days);
    }
}