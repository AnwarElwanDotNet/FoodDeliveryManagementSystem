using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class ChangeEmailDto : BaseDto
    {
        [Required(ErrorMessage = "NewEmailRequired")]
        [EmailAddress(ErrorMessage = "EmailInvalid")]
        public string NewEmail { get; set; } = null!;
    }
}
