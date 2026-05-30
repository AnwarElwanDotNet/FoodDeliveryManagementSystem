using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class TbCategory : BaseTable
    {
        public TbCategory()
        {
            TbMenuItem = new HashSet<TbMenuItem>();
            TbRestaurantCategory = new HashSet<TbRestaurantCategory>();
        }
        public string CategoryAname { get; set; } = null!;
        public string CategoryEname { get; set; } = null!;
        public virtual ICollection<TbMenuItem>? TbMenuItem { get; set; }
        public virtual ICollection<TbRestaurantCategory>? TbRestaurantCategory { get; set; }

    }
}
