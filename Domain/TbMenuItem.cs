using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class TbMenuItem : BaseTable
    {
        public TbMenuItem()
        {
            TbCartItem = new HashSet<TbCartItem>();
            TbMenuItemOption = new HashSet<TbMenuItemOption>();
            TbOrderItem = new HashSet<TbOrderItem>();
        }
        public string MenuItemAname { get; set; } = null!;
        public string MenuItemEname { get; set; } = null!;

        public decimal Price { get; set; }

        public Guid CategoryId { get; set; }
        public Guid RestaurantId { get; set; }
        public string? Description { get; set; }
        public virtual ICollection<TbCartItem>? TbCartItem { get; set; } 
        public virtual TbCategory? TbCategory { get; set; }
        public virtual TbRestaurant? TbRestaurant { get; set; }
        public virtual ICollection<TbMenuItemOption>? TbMenuItemOption { get; set; } 
        public virtual ICollection<TbOrderItem>? TbOrderItem { get; set; } 
    }
}
