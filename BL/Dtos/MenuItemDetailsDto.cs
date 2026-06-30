using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Dtos
{
    public class MenuItemDetailsDto : BaseDto
    {
        public string MenuItemAname { get; set; } = null!;
        public string MenuItemEname { get; set; } = null!;
        public decimal Price { get; set; }

        public Guid CategoryId { get; set; }

        // image optional (لو عندك mapping)
        public string? ImageUrl { get; set; }

        // options
        public List<MenuItemOptionDto> Options { get; set; } = new();
    }
}
