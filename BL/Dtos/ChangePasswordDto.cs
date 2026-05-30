using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class ChangePasswordDto : BaseDto
    {
        [Required(ErrorMessage = "CurrentPasswordRequired")]
        public string CurrentPassword { get; set; } = null!;

        [Required(ErrorMessage = "NewPasswordRequired")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "PasswordLength")]
        public string NewPassword { get; set; } = null!;

        [Required(ErrorMessage = "ConfirmPasswordRequired")]
        [Compare("NewPassword", ErrorMessage = "PasswordMismatch")]
        public string ConfirmNewPassword { get; set; } = null!;
    }
}
