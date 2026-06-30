using System;
using System.Collections.Generic;

namespace BL.Dtos
{
    public class SaveCartDto
    {
        public Guid RestaurantId { get; set; }
        public List<SaveCartItemDto> Items { get; set; } = new();
    }

   
}