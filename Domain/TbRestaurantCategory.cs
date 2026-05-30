using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class TbRestaurantCategory : BaseTable
    {
        public Guid RestaurantId { get; set; }
        public Guid CategoryId { get; set; }
        public virtual TbRestaurant? TbRestaurant { get; set; } 
        public virtual TbCategory? TbCategory { get; set; }
    }
}
