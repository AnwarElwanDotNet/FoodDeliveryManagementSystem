using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class TbRating : BaseTable
    {
        public Guid UserId { get; set; }
        public Guid RestaurantId { get; set; }
        public Guid OrderId { get; set; }
        public int Value { get; set; } // 1-5
        public string? Comment { get; set; }
        public bool IsAllowed { get; set; }
        public virtual TbRestaurant? TbRestaurant { get; set; }
        public virtual TbOrder? TbOrder { get; set; }
    }
}
