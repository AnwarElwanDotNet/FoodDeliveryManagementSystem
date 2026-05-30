using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class TbMenuItemOption : BaseTable
    {
        public Guid MenuItemId { get; set; }
        public Guid OptionId { get; set; }

        public decimal ExtraPrice { get; set; }

        public virtual TbMenuItem? TbMenuItem { get; set; } 
        public virtual TbOption? TbOption { get; set; } 
    }
}
