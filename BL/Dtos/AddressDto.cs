using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class AddressDto : BaseDto
    {
        [Required(ErrorMessage = "FullAaddressRequired")]
        [MaxLength(250, ErrorMessage = "FullAaddressMaxLength")]
        public string FullAaddress { get; set; } = null!;

        //[Required(ErrorMessage = "FullEaddressRequired")]
        //[MaxLength(250, ErrorMessage = "FullEaddressMaxLength")]
        public string? FullEaddress { get; set; }

        [Range(-90, 90, ErrorMessage = "LatitudeRange")]
        public double Latitude { get; set; } = 0;

        [Range(-180, 180, ErrorMessage = "LongitudeRange")]
        public double Longitude { get; set; } = 0;

        public Guid UserId { get; set; }
        public bool IsDefault { get; set; } = false;

    }
}
