using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace FoodDeliverySystem.Areas.admin.ViewModels
{
    public class OrderDriverAssignmentVM
    {
        public OrderDriverAssignmentVM()
        {
            Drivers = new List<SelectListItem>();
        }

        public Guid? Id { get; set; }

        [Required(ErrorMessage = "DriverRequired")]
        public Guid? DriverId { get; set; }

        public string? FirstName { get; set; } = null;
        public string? LastName { get; set; } = null;

        public string? Phone { get; set; } = null;

        public string? RestaurantAname { get; set; } = null;

        public string? FullAaddress { get; set; } = null;

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public DateTime CreatedDate { get; set; }

        public List<SelectListItem> Drivers { get; set; }
    }
}
