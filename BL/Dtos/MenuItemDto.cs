using System;
using System.ComponentModel.DataAnnotations;

namespace BL.Dtos
{
    public class MenuItemDto : BaseDto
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

        [Required(ErrorMessage = "PriceRequired")]
        [Range(1, 100000,
            ErrorMessage = "PriceRange")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "CategoryRequired")]
        public Guid CategoryId { get; set; }

        [Required(ErrorMessage = "RestaurantRequired")]
        public Guid RestaurantId { get; set; }

        [MaxLength(500,
            ErrorMessage = "ImageUrlMaxLength")]
        public string? ImageUrl { get; set; }

        public List<MenuItemOptionDto>? Options { get; set; }
            = new List<MenuItemOptionDto>();
    }
}