using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class PaymentDto : BaseDto
    {
        [Required(ErrorMessage = "OrderIdRequired")]
        public Guid OrderId { get; set; }

        [Range(0.01, 1000000, ErrorMessage = "AmountRange")]
        public decimal Amount { get; set; }

        [MaxLength(50, ErrorMessage = "PaymentMethodMaxLength")]
        public string? PaymentMethod { get; set; }

        [Required(ErrorMessage = "PaymentStatusRequired")]
        [MaxLength(50, ErrorMessage = "PaymentStatusMaxLength")]
        public string Status { get; set; } = null!;
    }
}
