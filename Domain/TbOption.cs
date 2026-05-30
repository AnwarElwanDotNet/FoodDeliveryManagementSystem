using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class TbOption : BaseTable
    {
        public TbOption()
        {
            TbCartItemOption = new HashSet<TbCartItemOption>();
            TbMenuItemOption = new HashSet<TbMenuItemOption>();
        }
        public string Name { get; set; } = null!;
        public virtual ICollection<TbCartItemOption>? TbCartItemOption { get; set; } 
        public virtual ICollection<TbMenuItemOption>? TbMenuItemOption { get; set; } 


    }
}
