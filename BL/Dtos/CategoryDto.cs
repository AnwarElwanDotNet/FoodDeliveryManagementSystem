using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class CategoryDto : BaseDto
    {
        [Required(ErrorMessage = "CategoryAnameRequired")]
        [MaxLength(100, ErrorMessage = "CategoryAnameMaxLength")]
        public string CategoryAname { get; set; } = null!;

        [Required(ErrorMessage = "CategoryEnameRequired")]
        [MaxLength(100, ErrorMessage = "CategoryEnameMaxLength")]
        public string CategoryEname { get; set; } = null!;

        [MaxLength(500, ErrorMessage = "ImageUrlMaxLength")]
        public string? ImageUrl { get; set; }
    }
}
