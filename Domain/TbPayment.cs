using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class TbPayment : BaseTable
    {
        public Guid OrderId { get; set; }

        public decimal Amount { get; set; }
        public string? PaymentMethod { get; set; }
        public virtual TbOrder? TbOrder { get; set; } 
    }
}
