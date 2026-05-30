using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class UserDto : BaseDto
    {
        [Required(ErrorMessage = "EmailRequired")]
        [EmailAddress(ErrorMessage = "EmailInvalid")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "PasswordRequired")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "PasswordLength")]
        public string Password { get; set; } = null!;

        [Compare("Password", ErrorMessage = "PasswordMismatch")]
        public string? ConfirmPassword { get; set; }

        [Required(ErrorMessage = "FirstNameRequired")]
        [StringLength(50, ErrorMessage = "FirstNameLength")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "LastNameRequired")]
        [StringLength(50, ErrorMessage = "LastNameLength")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "PhoneRequired")]
        [Phone(ErrorMessage = "PhoneInvalid")]
        public string Phone { get; set; } = null!;

        public string? Role { get; set; }

        public string? ReturnUrl { get; set; }
    }
}
