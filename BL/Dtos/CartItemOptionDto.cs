using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class CartItemOptionDto : BaseDto
    {
        [Required(ErrorMessage = "CartItemRequired")]
        public Guid CartItemId { get; set; }

        [Required(ErrorMessage = "OptionRequired")]
        public Guid OptionId { get; set; }
    }
}
