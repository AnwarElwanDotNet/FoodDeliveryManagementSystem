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
            // تم إضافة Rejected و Cancelled لكل الحالات قبل التوصيل
            
            { OrderStatus.Pending, new() { OrderStatus.Accepted, OrderStatus.Rejected, OrderStatus.Cancelled } },

            { OrderStatus.Accepted, new() { OrderStatus.Preparing, OrderStatus.Rejected, OrderStatus.Cancelled } },

            { OrderStatus.Preparing, new() { OrderStatus.Ready, OrderStatus.Rejected, OrderStatus.Cancelled } },

            { OrderStatus.Ready, new() { OrderStatus.OnTheWay, OrderStatus.Rejected, OrderStatus.Cancelled } },

            { OrderStatus.OnTheWay, new() { OrderStatus.Delivered, OrderStatus.Rejected, OrderStatus.Cancelled } }
        };
    }
}