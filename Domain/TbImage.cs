using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class TbImage : BaseTable
    {
        public string ImageUrl { get; set; } = null!;

        public ImageType EntityType { get; set; } // نوع الكيان

        public Guid EntityId { get; set; } // Id الكيان

        public bool IsMain { get; set; }

        public int DisplayOrder { get; set; }
    }
}
