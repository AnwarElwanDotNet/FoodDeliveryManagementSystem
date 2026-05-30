using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class OrderItemDto : BaseDto
    {
        [Required(ErrorMessage = "OrderRequired")]
        public Guid OrderId { get; set; }

        public Guid? MenuItemId { get; set; }

        [Required(ErrorMessage = "MenuItemAnameRequired")]
        [MaxLength(100, ErrorMessage = "MenuItemAnameMaxLength")]
        public string MenuItemAname { get; set; } = null!;

        [Required(ErrorMessage = "MenuItemEnameRequired")]
        [MaxLength(100, ErrorMessage = "MenuItemEnameMaxLength")]
        public string MenuItemEname { get; set; } = null!;

        [Required(ErrorMessage = "PriceAtTimeRequired")]
        [Range(0.01, 1000000, ErrorMessage = "PriceAtTimeRange")]
        public decimal PriceAtTime { get; set; }

        [Required(ErrorMessage = "QuantityRequired")]
        [Range(1, 1000, ErrorMessage = "QuantityRange")]
        public int Quantity { get; set; }

        public string? OptionsSnapshot { get; set; }

        public decimal TotalPrice => PriceAtTime * Quantity;
    }
}
