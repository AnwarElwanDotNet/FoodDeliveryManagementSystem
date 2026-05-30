using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class VwMenuItem
    {
        public Guid Id { get; set; }

        public string MenuItemAname { get; set; } = null!;
        public string MenuItemEname { get; set; } = null!;

        public decimal Price { get; set; }

        public Guid CategoryId { get; set; }
        public string CategoryAname { get; set; } = null!;
        public string CategoryEname { get; set; } = null!;

        public Guid RestaurantId { get; set; }
        public string RestaurantAname { get; set; } = null!;
        public string RestaurantEname { get; set; } = null!;

        public int CurrentState { get; set; }

        public DateTime CreatedDate { get; set; }

        // 🔥 ADD THIS
        public int OptionsCount { get; set; }
    }
}
