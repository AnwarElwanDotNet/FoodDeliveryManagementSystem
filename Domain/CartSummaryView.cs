using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class CartSummaryView
    {
        public Guid CartId { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Status { get; set; }

        public Guid UserId { get; set; }
        public string UserName { get; set; }

        public Guid RestaurantId { get; set; }
        public string RestaurantAname { get; set; }
        public string RestaurantEname { get; set; }

        public int ItemsCount { get; set; }
        public int TotalQuantity { get; set; }
    }
}
