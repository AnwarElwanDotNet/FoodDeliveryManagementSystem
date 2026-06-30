using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Dtos
{
    public class RestaurantDetailsDto : BaseDto
    {
        // ================= Restaurant Base Info =================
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
        public int PreparationTimeMinutes { get; set; }
        public string? Description { get; set; }

        // ================= Categories =================
        public List<CategoryDto> Categories { get; set; } = new();

        // ================= Menu =================
        public List<MenuItemDetailsDto> MenuItems { get; set; } = new();

        // ================= Images =================
        public List<string> Images { get; set; } = new();
        public List<RatingDto> Reviews { get; set; } = new();

        // ================= Ratings Summary =================
        public int TotalRatings { get; set; }
        public decimal AverageRating { get; set; }
    }
}
