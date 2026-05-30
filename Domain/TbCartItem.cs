using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class TbCartItem : BaseTable
    {
        public TbCartItem()
        {
            TbCartItemOption = new HashSet<TbCartItemOption>();
        }
        public Guid CartId { get; set; }
        public Guid MenuItemId { get; set; }

        public int Quantity { get; set; }
        public virtual TbCart? TbCart { get; set; }
        public virtual TbMenuItem? TbMenuItem { get; set; }
        public virtual ICollection<TbCartItemOption>? TbCartItemOption { get; set; } 
    }
}
