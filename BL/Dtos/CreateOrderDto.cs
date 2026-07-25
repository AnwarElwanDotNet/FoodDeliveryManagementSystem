using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dtos
{
    public class CreateOrderDto
    {
        public string PaymentMethod { get; set; } // "CASH" or "ONLINE"
        public List<CreateOrderItemDto> Items { get; set; }
    }
}
