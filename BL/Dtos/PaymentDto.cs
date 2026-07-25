using System;
using System.ComponentModel.DataAnnotations;

namespace BL.Dtos
{
    public class PaymentDto : BaseDto
    {
        public Guid OrderId { get; set; }  // ✅ نفس نوع الجدول

        [Range(0.01, 1000000, ErrorMessage = "AmountRange")]
        public decimal Amount { get; set; }

        [MaxLength(50, ErrorMessage = "PaymentMethodMaxLength")]
        public string? PaymentMethod { get; set; }

    }
}