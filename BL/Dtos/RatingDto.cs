using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class RatingDto : BaseDto
    {
        [Required(ErrorMessage = "UserIdRequired")]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "RestaurantIdRequired")]
        public Guid RestaurantId { get; set; }

        [Required(ErrorMessage = "OrderIdRequired")]
        public Guid OrderId { get; set; }

        [Range(1, 5, ErrorMessage = "RatingValueRange")]
        public int Value { get; set; } // 1-5

        [MaxLength(500, ErrorMessage = "CommentMaxLength")]
        public string? Comment { get; set; }

        public bool IsAllowed { get; set; }
    }
}
