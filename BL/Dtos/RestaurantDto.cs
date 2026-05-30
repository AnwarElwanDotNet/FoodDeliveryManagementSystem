using System;
using System.ComponentModel.DataAnnotations;

namespace BL.Dtos
{
    public class RestaurantDto : BaseDto
    {
        [Required(ErrorMessage = "RestaurantAnameRequired")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "RestaurantAnameLength")]
        public string RestaurantAname { get; set; } = null!;

        [Required(ErrorMessage = "RestaurantEnameRequired")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "RestaurantEnameLength")]
        public string RestaurantEname { get; set; } = null!;

        [Range(0, 5, ErrorMessage = "RatingRange")]
        public decimal? Rating { get; set; }

        public bool IsOpen { get; set; }

        [Range(-90, 90, ErrorMessage = "LatitudeRange")]
        public double Latitude { get; set; }

        [Range(-180, 180, ErrorMessage = "LongitudeRange")]
        public double Longitude { get; set; }

        public TimeSpan? OpenTime { get; set; }

        public TimeSpan? CloseTime { get; set; }

        [Phone(ErrorMessage = "InvalidPhone")]
        [StringLength(20, ErrorMessage = "PhoneMaxLength")]
        public string? Phone { get; set; }

        [StringLength(300, ErrorMessage = "AddressMaxLength")]
        public string? Address { get; set; }

        [Url(ErrorMessage = "InvalidUrl")]
        public string? LogoUrl { get; set; }

        public bool IsActive { get; set; } = true;

        [Range(1, 240, ErrorMessage = "PreparationTimeRange")]
        public int PreparationTimeMinutes { get; set; }

        [StringLength(500, ErrorMessage = "ImageUrlMaxLength")]
        public string? ImageUrl { get; set; }
    }
}