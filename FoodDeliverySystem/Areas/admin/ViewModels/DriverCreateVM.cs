using System.ComponentModel.DataAnnotations;

namespace FoodDeliverySystem.Areas.admin.ViewModels
{
    public class DriverCreateVM
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "DriverAnameRequired")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "DriverAnameLength")]
        public string DriverAname { get; set; } = null!;

        [Required(ErrorMessage = "DriverEnameRequired")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "DriverEnameLength")]
        public string DriverEname { get; set; } = null!;

        [Required(ErrorMessage = "PhoneRequired")]
        [RegularExpression(@"^01[0-9]{9}$", ErrorMessage = "PhoneInvalid")]
        public string Phone { get; set; } = null!;

        public bool IsOnline { get; set; }
        public bool IsBusy { get; set; }

        [Range(-90, 90, ErrorMessage = "LatitudeRange")]
        public double CurrentLatitude { get; set; }

        [Range(-180, 180, ErrorMessage = "LongitudeRange")]
        public double CurrentLongitude { get; set; }

        public DateTime? LastLocationUpdate { get; set; }

        public string? ImageUrl { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}
