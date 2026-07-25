using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dtos
{
    public class CreatePaymentDto 
    {
        public Guid OrderId { get; set; }
        public string PaymentMethod { get; set; } // "CASH" or "ONLINE"
        public decimal Amount { get; set; }
    }
}
