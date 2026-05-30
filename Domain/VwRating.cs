using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class VwRating
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? UserName { get; set; }

        public Guid RestaurantId { get; set; }
        public string RestaurantAname { get; set; } = null!;
        public string RestaurantEname { get; set; } = null!;

        public Guid OrderId { get; set; }

        public int Value { get; set; }
        public string? Comment { get; set; }
        public bool IsAllowed { get; set; }

        public DateTime? CreatedDate { get; set; }
    }
}
