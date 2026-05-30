using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class RatingListDto : BaseDto
    {
        [MaxLength(100, ErrorMessage = "FirstNameMaxLength")]
        public string FirstName { get; set; } = null!;

        [MaxLength(100, ErrorMessage = "LastNameMaxLength")]
        public string LastName { get; set; } = null!;

        [MaxLength(100, ErrorMessage = "UserNameMaxLength")]
        public string? UserName { get; set; }

        [Required(ErrorMessage = "RestaurantAnameRequired")]
        [MaxLength(150, ErrorMessage = "RestaurantAnameMaxLength")]
        public string RestaurantAname { get; set; } = null!;

        [Required(ErrorMessage = "RestaurantEnameRequired")]
        [MaxLength(150, ErrorMessage = "RestaurantEnameMaxLength")]
        public string RestaurantEname { get; set; } = null!;

        [Required(ErrorMessage = "OrderIdRequired")]
        public Guid OrderId { get; set; }

        [Range(1, 5, ErrorMessage = "RatingValueRange")]
        public int Value { get; set; }

        [MaxLength(500, ErrorMessage = "CommentMaxLength")]
        public string? Comment { get; set; }

        public bool IsAllowed { get; set; }

        public DateTime? CreatedDate { get; set; }
    }
}
