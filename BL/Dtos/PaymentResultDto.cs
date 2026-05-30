using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class PaymentResultDto : BaseDto
    {
        // =========================
        // PAYMENT
        // =========================

        [Required(ErrorMessage = "OrderIdRequired")]
        public Guid OrderId { get; set; }

        [Range(0.01, 1000000, ErrorMessage = "AmountRange")]
        public decimal Amount { get; set; }

        [MaxLength(50, ErrorMessage = "PaymentMethodMaxLength")]
        public string? PaymentMethod { get; set; }

        public DateTime CreatedDate { get; set; }


        // =========================
        // ORDER
        // =========================

        [Range(0, 1000000, ErrorMessage = "SubTotalRange")]
        public decimal SubTotal { get; set; }

        [Range(0, 100000, ErrorMessage = "DeliveryFeeRange")]
        public decimal DeliveryFee { get; set; }

        [Range(0, 1000000, ErrorMessage = "TotalPriceRange")]
        public decimal TotalPrice { get; set; }

        public DateTime? AcceptedAt { get; set; }
        public DateTime? PreparingAt { get; set; }
        public DateTime? PickedUpAt { get; set; }
        public DateTime? DeliveredAt { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        [Required(ErrorMessage = "AddressIdRequired")]
        public Guid AddressId { get; set; }


        // =========================
        // CUSTOMER
        // =========================

        [Required(ErrorMessage = "UserIdRequired")]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "FirstNameRequired")]
        [MaxLength(100, ErrorMessage = "FirstNameMaxLength")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "LastNameRequired")]
        [MaxLength(100, ErrorMessage = "LastNameMaxLength")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "PhoneRequired")]
        [MaxLength(20, ErrorMessage = "PhoneMaxLength")]
        public string Phone { get; set; } = null!;

        [MaxLength(100, ErrorMessage = "UserNameMaxLength")]
        public string? UserName { get; set; }

        [EmailAddress(ErrorMessage = "InvalidEmail")]
        public string? Email { get; set; }


        // =========================
        // RESTAURANT
        // =========================

        [Required(ErrorMessage = "RestaurantIdRequired")]
        public Guid RestaurantId { get; set; }

        [Required(ErrorMessage = "RestaurantAnameRequired")]
        [MaxLength(150, ErrorMessage = "RestaurantAnameMaxLength")]
        public string RestaurantAname { get; set; } = null!;

        [Required(ErrorMessage = "RestaurantEnameRequired")]
        [MaxLength(150, ErrorMessage = "RestaurantEnameMaxLength")]
        public string RestaurantEname { get; set; } = null!;


        // =========================
        // DRIVER
        // =========================

        public Guid? DriverId { get; set; }

        [MaxLength(150, ErrorMessage = "DriverAnameMaxLength")]
        public string? DriverAname { get; set; }

        [MaxLength(150, ErrorMessage = "DriverEnameMaxLength")]
        public string? DriverEname { get; set; }
    }
}
