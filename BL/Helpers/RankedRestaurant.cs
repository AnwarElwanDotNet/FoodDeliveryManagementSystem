using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Helpers
{
    public class RankedRestaurant
    {
        public Guid Id { get; set; }
        public string RestaurantAname { get; set; }
        public string RestaurantEname { get; set; }
        public bool IsOpen { get; set; }
        public bool IsActive { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Distance { get; set; }
    }
}
