using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public enum PaymentStatus
    {
        Pending = 1,
        Paid = 2,
        Failed = 3,
        Hidden = 0
    }
}
