using System;
using System.ComponentModel.DataAnnotations;

namespace BL.Dtos
{
    public class MenuItemListDto : BaseDto
    {
        [Required(ErrorMessage = "MenuItemAnameRequired")]
        [StringLength(100,
            MinimumLength = 2,
            ErrorMessage = "MenuItemAnameLength")]
        public string MenuItemAname { get; set; } = null!;

        [Required(ErrorMessage = "MenuItemEnameRequired")]
        [StringLength(100,
            MinimumLength = 2,
            ErrorMessage = "MenuItemEnameLength")]
        public string MenuItemEname { get; set; } = null!;

        [Range(1, 100000,
            ErrorMessage = "PriceRange")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "CategoryAnameRequired")]
        [MaxLength(100,
            ErrorMessage = "CategoryAnameMaxLength")]
        public string CategoryAname { get; set; } = null!;

        [Required(ErrorMessage = "CategoryEnameRequired")]
        [MaxLength(100,
            ErrorMessage = "CategoryEnameMaxLength")]
        public string CategoryEname { get; set; } = null!;

        [Required(ErrorMessage = "RestaurantAnameRequired")]
        [MaxLength(100,
            ErrorMessage = "RestaurantAnameMaxLength")]
        public string RestaurantAname { get; set; } = null!;

        [Required(ErrorMessage = "RestaurantEnameRequired")]
        [MaxLength(100,
            ErrorMessage = "RestaurantEnameMaxLength")]
        public string RestaurantEname { get; set; } = null!;

        public DateTime CreatedDate { get; set; }

        [MaxLength(500,
            ErrorMessage = "ImageUrlMaxLength")]
        public string ImageUrl { get; set; } = "/images/no-image.png";

        [Required(ErrorMessage = "CategoryRequired")]
        public Guid CategoryId { get; set; }

        [Required(ErrorMessage = "RestaurantRequired")]
        public Guid RestaurantId { get; set; }

        [Range(0, 100,
            ErrorMessage = "OptionsCountRange")]
        public int OptionsCount { get; set; } = 0;
    }
}