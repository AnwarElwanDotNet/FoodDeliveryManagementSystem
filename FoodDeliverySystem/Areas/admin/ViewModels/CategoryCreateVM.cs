using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace FoodDeliverySystem.Areas.Admin.ViewModels
{
    public class CategoryCreateVM
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "اسم الفئة باللغة العربية مطلوب")]
        [StringLength(100, ErrorMessage = "CategoryAnameMaxLength")]
        public string CategoryAname { get; set; } = null!;

        [Required(ErrorMessage = "CategoryEnameRequired")]
        [StringLength(100, ErrorMessage = "CategoryEnameMaxLength")]
        public string CategoryEname { get; set; } = null!;

        public string? ImageUrl { get; set; }
        public IFormFile? ImageFile { get; set; } = null!;
    }
}
