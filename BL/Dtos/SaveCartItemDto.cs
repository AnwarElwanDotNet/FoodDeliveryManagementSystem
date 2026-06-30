using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Dtos
{
    public class SaveCartItemDto
    {
        public Guid MenuItemId { get; set; }
        public int Quantity { get; set; }
        public List<Guid> OptionIds { get; set; } = new();
    }
}
