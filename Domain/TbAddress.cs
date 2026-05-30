using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class TbAddress : BaseTable
    {
        public TbAddress()
        {
            TbOrder = new HashSet<TbOrder>();
        }
        public string FullAaddress { get; set; } = null!;
        public string FullEaddress { get; set; } = null!;

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public Guid UserId { get; set; }
        public virtual ICollection<TbOrder>? TbOrder { get; set; }



    }
}
