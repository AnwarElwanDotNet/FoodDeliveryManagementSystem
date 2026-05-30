using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace BL.Dtos
{
    public class DriverDto : BaseDto
    {
        // ================= NAMES =================

        [Required(ErrorMessage = "DriverAnameRequired")]
        [StringLength(100,
            MinimumLength = 3,
            ErrorMessage = "DriverAnameLength")]
        public string DriverAname { get; set; } = null!;

        [Required(ErrorMessage = "DriverEnameRequired")]
        [StringLength(100,
            MinimumLength = 3,
            ErrorMessage = "DriverEnameLength")]
        public string DriverEname { get; set; } = null!;


        // ================= USER =================

        public Guid? UserId { get; set; }


        // ================= PHONE =================

        [Required(ErrorMessage = "PhoneRequired")]
        [RegularExpression(@"^01[0-9]{9}$",
            ErrorMessage = "PhoneInvalid")]
        public string Phone { get; set; } = null!;


        // ================= STATUS =================

        public bool IsOnline { get; set; }
        public bool IsBusy { get; set; }


        // ================= LOCATION =================

        [Range(-90, 90,
            ErrorMessage = "LatitudeRange")]
        public double CurrentLatitude { get; set; }

        [Range(-180, 180,
            ErrorMessage = "LongitudeRange")]
        public double CurrentLongitude { get; set; }


        // ================= SYSTEM =================

        public DateTime? LastLocationUpdate { get; set; }

        [MaxLength(500,
            ErrorMessage = "ImageUrlMaxLength")]
        public string? ImageUrl { get; set; }
    }
}