using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class RestaurantListDto : BaseDto
    {
        [Required(ErrorMessage = "RestaurantAnameRequired")]
        [StringLength(150, ErrorMessage = "RestaurantAnameLength")]
        public string RestaurantAname { get; set; } = string.Empty;

        [Required(ErrorMessage = "RestaurantEnameRequired")]
        [StringLength(150, ErrorMessage = "RestaurantEnameLength")]
        public string RestaurantEname { get; set; } = string.Empty;

        [Range(0, 5, ErrorMessage = "RatingRange")]
        public decimal? Rating { get; set; }

        public bool IsOpen { get; set; }

        public bool IsActive { get; set; }

        [StringLength(500, ErrorMessage = "ImageUrlMaxLength")]
        public string? ImageUrl { get; set; }
    }
}
