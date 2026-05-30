using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class TbCart : BaseTable
    {
        public TbCart()
        {
            TbCartItem = new HashSet<TbCartItem>();
        }
        public Guid UserId { get; set; }
        public Guid RestaurantId { get; set; }
        public virtual TbRestaurant? TbRestaurant { get; set; }
        public virtual ICollection<TbCartItem>? TbCartItem { get; set; }
    }
}
