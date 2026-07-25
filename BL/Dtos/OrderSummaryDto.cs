using Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class OrderSummaryDto : BaseDto
    {
        [Required(ErrorMessage = "CustomerNameRequired")]
        [MaxLength(150, ErrorMessage = "CustomerNameMaxLength")]
        public string CustomerName { get; set; } = null!;

        [Required(ErrorMessage = "RestaurantNameRequired")]
        [MaxLength(150, ErrorMessage = "RestaurantNameMaxLength")]
        public string RestaurantName { get; set; } = null!;

        [Range(0, 1000000, ErrorMessage = "TotalPriceRange")]
        public decimal TotalPrice { get; set; }

        [Required(ErrorMessage = "CurrentStateRequired")]
        [MaxLength(50, ErrorMessage = "CurrentStateMaxLength")]
        public string CurrentState { get; set; } = null!;

        [Required(ErrorMessage = "CreatedDateRequired")]
        public DateTime CreatedDate { get; set; }
        public OrderStatus Status { get; set; }

    }
}
