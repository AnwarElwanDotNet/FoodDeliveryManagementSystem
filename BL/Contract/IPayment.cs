using BL.Contract;
using BL.Dtos;
using Domain;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IPayment : IBaseService<TbPayment, PaymentDto>
{
    Task<List<PaymentResultDto>> GetAllPayments();
    Task<Guid> CreatePaymentAsync(Guid orderId, string paymentMethod, decimal amount);
    Task<bool> UpdatePaymentStatusAsync(Guid paymentId, string status);
    Task<PaymentResultDto> GetPaymentByOrderIdAsync(Guid orderId);
    Task<PaymentResultDto> GetPaymentByIdAsync(Guid paymentId);
    Task<PaymentResultDto> ProcessPaymentAsync(Guid paymentId);
}