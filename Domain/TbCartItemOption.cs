using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class TbCartItemOption : BaseTable
    {
        public Guid CartItemId { get; set; }
        public Guid OptionId { get; set; }
        public virtual TbCartItem? TbCartItem { get; set; }
        public virtual TbOption? TbOption { get; set; }
    }
}
