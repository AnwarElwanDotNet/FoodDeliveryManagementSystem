using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public enum OrderStatus
    {
        Pending = 1,
        Accepted = 2,
        Preparing = 3,
        Ready = 4,
        OnTheWay = 5,
        Delivered = 6,
        Cancelled = 7,
        Rejected = 8
    }
}
