using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Dtos
{
    public class ForgotPasswordDto : BaseDto
    {
        public string Email { get; set; } = string.Empty;
    }
}
