using System;
using System.ComponentModel.DataAnnotations;

namespace BL.Dtos
{
    public class MenuItemOptionDto : BaseDto
    {
        [Required(ErrorMessage = "MenuItemRequired")]
        public Guid MenuItemId { get; set; }

        [Required(ErrorMessage = "OptionRequired")]
        public Guid OptionId { get; set; }

        [Required(ErrorMessage = "OptionAnameRequired")]
        [StringLength(100,
            MinimumLength = 2,
            ErrorMessage = "OptionAnameLength")]
        public string OptionAname { get; set; } = null!;

        [Required(ErrorMessage = "OptionEnameRequired")]
        [StringLength(100,
            MinimumLength = 2,
            ErrorMessage = "OptionEnameLength")]
        public string OptionEname { get; set; } = null!;

        [Range(0, 100000,
            ErrorMessage = "ExtraPriceRange")]
        public decimal ExtraPrice { get; set; }

        public bool IsSelected { get; set; }

        [StringLength(500,
            ErrorMessage = "ImageUrlMaxLength")]
        public string? ImageUrl { get; set; }
    }
}