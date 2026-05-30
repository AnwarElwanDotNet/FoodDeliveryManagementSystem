using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Dtos
{
    public class UserResultDto
    {
        public bool Success { get; set; }

        public string? Token { get; set; }
        public string? Message { get; set; }

        public IEnumerable<string>? Errors { get; set; } = new List<string>();
    }
}
