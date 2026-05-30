using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class LoginDto
    {
        [Required(ErrorMessage = "EmailRequired")]
        [EmailAddress(ErrorMessage = "EmailInvalid")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "PasswordRequired")]
        public string Password { get; set; } = null!;

        // اختياري لو هتستخدمه في MVC redirect بعد login
        public string? ReturnUrl { get; set; }
    }
}
