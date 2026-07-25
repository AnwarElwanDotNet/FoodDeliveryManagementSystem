using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class CartItemDto : BaseDto
    {
        public Guid? CartId { get; set; }  // ✅ غيرت من Guid لـ Guid?

        [Required(ErrorMessage = "MenuItemRequired")]
        public Guid MenuItemId { get; set; }

        [Range(1, 100, ErrorMessage = "QuantityRange")]
        public int Quantity { get; set; }

        // ✅ أضف دول
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
    }
}