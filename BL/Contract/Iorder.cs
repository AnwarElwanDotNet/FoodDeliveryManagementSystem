using BL.Dtos;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Contract
{
    public interface Iorder : IBaseService<TbOrder,OrderDto>
    {
        Task<List<OrderSummaryDto>> GetOrdersAsync();
        Task<OrderDetailsDto?> GetOrderDetailsAsync(Guid id);

        Task AcceptOrderAsync(Guid id);

        Task StartPreparingAsync(Guid id);

        Task MarkReadyAsync(Guid id);

        Task DispatchAsync(Guid id);

        Task DeliverAsync(Guid id);

        Task CancelOrderAsync(Guid id);

    }
}
