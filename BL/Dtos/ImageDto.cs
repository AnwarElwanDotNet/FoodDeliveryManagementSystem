using Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class ImageDto : BaseDto
    {
        [Required(ErrorMessage = "ImageUrlRequired")]
        [MaxLength(500, ErrorMessage = "ImageUrlMaxLength")]
        public string ImageUrl { get; set; } = null!;

        [Required(ErrorMessage = "EntityTypeRequired")]
        public ImageType EntityType { get; set; }

        [Required(ErrorMessage = "EntityIdRequired")]
        public Guid EntityId { get; set; }

        public bool IsMain { get; set; }

        [Range(0, 1000, ErrorMessage = "DisplayOrderRange")]
        public int DisplayOrder { get; set; }
    }
}
