using System;
using System.Collections.Generic;

namespace BL.Dtos
{
    public class CreatePaymentRequest
    {
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";  // ✅ العملة دولار أمريكي
        public string? PaymentMethod { get; set; } = "PayPal";
        public List<PaymentItemDto> Items { get; set; }
    }
}