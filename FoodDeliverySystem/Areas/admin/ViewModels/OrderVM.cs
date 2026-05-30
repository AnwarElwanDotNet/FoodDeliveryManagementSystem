using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace FoodDeliverySystem.Areas.admin.ViewModels
{
    public class OrderVM
    {
        // ================= IDENTIFIER =================
        [Required(ErrorMessage = "OrderIdRequired")]
        public Guid Id { get; set; }

        // ================= CORE =================
        [Required(ErrorMessage = "UserRequired")]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "RestaurantRequired")]
        public Guid RestaurantId { get; set; }

        public Guid? DriverId { get; set; }

        [Required(ErrorMessage = "AddressRequired")]
        public Guid AddressId { get; set; }

        // ================= LOCATION =================
        [Range(-90, 90, ErrorMessage = "LatitudeRange")]
        public double Latitude { get; set; }

        [Range(-180, 180, ErrorMessage = "LongitudeRange")]
        public double Longitude { get; set; }

        // ================= PRICING =================
        [Range(0, double.MaxValue, ErrorMessage = "SubTotalRange")]
        public decimal SubTotal { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "DeliveryFeeRange")]
        public decimal DeliveryFee { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "TotalPriceRange")]
        public decimal TotalPrice { get; set; }

        // ================= DISPLAY ONLY =================
        public string? UserName { get; set; }
        public string? UserPhone { get; set; }

        public string? RestaurantAname { get; set; }
        public string? RestaurantEname { get; set; }

        public string? DriverAname { get; set; }
        public string? DriverEname { get; set; }

        // ================= DROPDOWN =================
        public List<SelectListItem> Drivers { get; set; } = new();
        public List<SelectListItem> Restaurants { get; set; } = new();
        public List<SelectListItem> Users { get; set; } = new();
        public List<SelectListItem> Addresses { get; set; } = new();
    }
}