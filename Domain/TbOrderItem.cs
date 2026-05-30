using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class TbOrderItem : BaseTable
    {
        public Guid OrderId { get; set; }
        public Guid? MenuItemId { get; set; }
        public string MenuItemAname { get; set; } = null!;
        public string MenuItemEname { get; set; } = null!;
        public decimal TotalPrice => PriceAtTime * Quantity;
        public decimal PriceAtTime { get; set; }

        public int Quantity { get; set; }

        public string? OptionsSnapshot { get; set; }
        public virtual TbOrder? TbOrder { get; set; } 
        public virtual TbMenuItem? TbMenuItem { get; set; } 
    }
}
