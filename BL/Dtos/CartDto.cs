using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class CartDto : BaseDto
    {
        [Required(ErrorMessage = "UserRequired")]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "RestaurantRequired")]
        public Guid RestaurantId { get; set; }
    }
}
