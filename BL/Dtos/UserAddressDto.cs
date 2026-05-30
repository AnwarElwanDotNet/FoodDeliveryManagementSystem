using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class UserAddressDto : BaseDto
    {
        [Required(ErrorMessage = "FullAaddressRequired")]
        [StringLength(250, ErrorMessage = "FullAaddressLength")]
        public string FullAaddress { get; set; } = null!;

        [Required(ErrorMessage = "FullEaddressRequired")]
        [StringLength(250, ErrorMessage = "FullEaddressLength")]
        public string FullEaddress { get; set; } = null!;

        [Required(ErrorMessage = "UserNameRequired")]
        [StringLength(100, ErrorMessage = "UserNameLength")]
        public string UserName { get; set; } = null!;

        [Range(-90, 90, ErrorMessage = "LatitudeRange")]
        public double Latitude { get; set; }

        [Range(-180, 180, ErrorMessage = "LongitudeRange")]
        public double Longitude { get; set; }
    }
}
