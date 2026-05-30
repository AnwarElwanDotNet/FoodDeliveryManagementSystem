using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class CartItemDto : BaseDto
    {
        [Required(ErrorMessage = "CartRequired")]
        public Guid CartId { get; set; }

        [Required(ErrorMessage = "MenuItemRequired")]
        public Guid MenuItemId { get; set; }

        [Range(1, 100, ErrorMessage = "QuantityRange")]
        public int Quantity { get; set; }
    }
}
