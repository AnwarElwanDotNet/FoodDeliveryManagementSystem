using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class TbRestaurant : BaseTable
    {
        public TbRestaurant()
        {
            TbCart = new HashSet<TbCart>();
            TbMenuItem = new HashSet<TbMenuItem>();
            TbOrder = new HashSet<TbOrder>();
            TbRestaurantCategory = new HashSet<TbRestaurantCategory>();
            TbRating = new HashSet<TbRating>();
        }
        public string RestaurantAname { get; set; } = null!;
        public string RestaurantEname { get; set; } = null!;

        public decimal? Rating { get; set; }
        public bool IsOpen { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public TimeSpan? OpenTime { get; set; }
        public TimeSpan? CloseTime { get; set; }
        public string Address { get; set; } = null!;
        public string? Phone { get; set; }
        public string? LogoUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public int PreparationTimeMinutes { get; set; }
        public string? Description { get; set; }
        public virtual ICollection<TbCart>? TbCart { get; set; }
        public virtual ICollection<TbMenuItem>? TbMenuItem { get; set; }
        public virtual ICollection<TbOrder>? TbOrder { get; set; }
        public virtual ICollection<TbRestaurantCategory>? TbRestaurantCategory { get; set; }
        public  virtual ICollection<TbRating>? TbRating { get; set; }

    }
}
