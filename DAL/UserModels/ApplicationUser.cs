using Domain;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.UserModels
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public ApplicationUser()
        {
            TbAddress = new HashSet<TbAddress>();
            TbCart = new HashSet<TbCart>();
            TbDriver = new HashSet<TbDriver>();
            TbOrder = new HashSet<TbOrder>();
            TbRating = new HashSet<TbRating>();
        }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;
        public ICollection<TbAddress> TbAddress { get; set; }
        public ICollection<TbCart> TbCart { get; set; }
        public ICollection<TbDriver> TbDriver { get; set; }
        public ICollection<TbOrder> TbOrder { get; set; }
        public ICollection<TbRating> TbRating { get; set; }

        public bool IsActive { get; set; } = true;

    }
}
