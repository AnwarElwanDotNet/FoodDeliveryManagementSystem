using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class RestaurantCategoryDto : BaseDto
    {
        [Required(ErrorMessage = "RestaurantIdRequired")]
        public Guid RestaurantId { get; set; }

        [Required(ErrorMessage = "CategoryIdRequired")]
        public Guid CategoryId { get; set; }
    }
}
