using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public enum DeleteAddressResult
    {
        
        Success,
        NotFound,
        AlreadyDeleted,
        HasActiveOrders
    }
}
