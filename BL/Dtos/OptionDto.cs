using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class OptionDto : BaseDto
    {
        [Required(ErrorMessage = "OptionNameRequired")]
        [StringLength(100,
            MinimumLength = 2,
            ErrorMessage = "OptionNameLength")]
        public string Name { get; set; } = null!;
    }
}
