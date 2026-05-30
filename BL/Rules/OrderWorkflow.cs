using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Rules
{
    public static class OrderWorkflow
    {
        public static readonly Dictionary<OrderStatus, List<OrderStatus>> AllowedTransitions = new()
        {
            { OrderStatus.Pending, new() { OrderStatus.Accepted, OrderStatus.Cancelled } },
            { OrderStatus.Accepted, new() { OrderStatus.Preparing, OrderStatus.Cancelled } },
            { OrderStatus.Preparing, new() { OrderStatus.Ready, OrderStatus.Cancelled } },
            { OrderStatus.Ready, new() { OrderStatus.OnTheWay, OrderStatus.Cancelled } },
            { OrderStatus.OnTheWay, new() { OrderStatus.Delivered } }
        };
    }
}
