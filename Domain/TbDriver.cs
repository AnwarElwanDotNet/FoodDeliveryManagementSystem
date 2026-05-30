using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class TbDriver : BaseTable
    {
        public TbDriver()
        {
            TbOrder = new HashSet<TbOrder>();
        }
        public string DriverAname { get; set; } = null!;
        public string DriverEname { get; set; } = null!;
        public Guid? UserId { get; set; }
      

        public string Phone { get; set; } = null!;

        public bool IsOnline { get; set; }
        public bool IsBusy { get; set; }
        public DateTime? LastLocationUpdate { get; set; }
        public double CurrentLatitude { get; set; }
        public double CurrentLongitude { get; set; }
        public virtual ICollection<TbOrder>? TbOrder { get; set; }
    }
}
