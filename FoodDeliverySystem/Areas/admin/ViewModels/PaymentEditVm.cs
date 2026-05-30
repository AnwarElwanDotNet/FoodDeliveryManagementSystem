using Domain;
using System.ComponentModel.DataAnnotations;

namespace FoodDeliverySystem.Areas.admin.ViewModels
{
    public class PaymentEditVm
    {
        // =========================
        // PAYMENT (READ ONLY)
        // =========================
        public Guid Id { get; set; }
        public Guid? OrderId { get; set; }
        public decimal? Amount { get; set; }
        public string? PaymentMethod { get; set; }
        public DateTime CreatedDate { get; set; }

        // =========================
        // ORDER (READ ONLY)
        // =========================
        public decimal? SubTotal { get; set; }
        public decimal? DeliveryFee { get; set; }
        public decimal? TotalPrice { get; set; }

        public DateTime? AcceptedAt { get; set; }
        public DateTime? PreparingAt { get; set; }
        public DateTime? PickedUpAt { get; set; }
        public DateTime? DeliveredAt { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public Guid? AddressId { get; set; }

        // =========================
        // CUSTOMER (READ ONLY)
        // =========================
        public Guid? UserId { get; set; }
        public string? FirstName { get; set; } = null!;
        public string? LastName { get; set; } = null!;
        public string? Phone { get; set; } = null!;
        public string? UserName { get; set; }
        public string? Email { get; set; }

        // =========================
        // RESTAURANT (READ ONLY)
        // =========================
        public Guid? RestaurantId { get; set; }
        public string? RestaurantAname { get; set; } = null!;
        public string? RestaurantEname { get; set; } = null!;

        // =========================
        // DRIVER (READ ONLY)
        // =========================
        public Guid? DriverId { get; set; }
        public string? DriverAname { get; set; }
        public string? DriverEname { get; set; }

        // =========================
        // ⭐ EDITABLE FIELD (ONLY ONE)
        // =========================
        [Required(ErrorMessage = "PaymentStatusRequired")]
        public PaymentStatus CurrentState { get; set; }
    }
}
