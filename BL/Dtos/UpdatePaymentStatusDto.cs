using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dtos
{
    public class UpdatePaymentStatusDto
    {
        public string Status { get; set; } // "Paid" or "Pending"
    }
}
