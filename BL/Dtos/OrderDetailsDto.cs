using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class OrderDetailsDto : BaseDto
    {
        public OrderDetailsDto()
        {
            Items = new List<OrderItemDto>();
        }

        // ================= IDs =================

        [Required(ErrorMessage = "UserRequired")]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "RestaurantRequired")]
        public Guid RestaurantId { get; set; }

        public Guid? DriverId { get; set; }
        public Guid? AddressId { get; set; }

        // ================= LOCATION =================

        [Range(-90, 90, ErrorMessage = "LatitudeRange")]
        public double Latitude { get; set; }

        [Range(-180, 180, ErrorMessage = "LongitudeRange")]
        public double Longitude { get; set; }

        // ================= PRICING =================

        [Range(0, 1000000, ErrorMessage = "SubTotalRange")]
        public decimal SubTotal { get; set; }

        [Range(0, 1000000, ErrorMessage = "DeliveryFeeRange")]
        public decimal DeliveryFee { get; set; }

        [Range(0, 1000000, ErrorMessage = "TotalPriceRange")]
        public decimal TotalPrice { get; set; }

        // ================= TIMELINE =================

        public DateTime? AcceptedAt { get; set; }
        public DateTime? PreparingAt { get; set; }
        public DateTime? PickedUpAt { get; set; }
        public DateTime? DeliveredAt { get; set; }

        // ================= STATUS =================

        public Domain.OrderStatus Status { get; set; } // ✅ جديد

        // ================= PAYMENT =================

        public string? PaymentMethod { get; set; }    // ✅ جديد
        public string? PaymentStatus { get; set; }    // ✅ جديد

        // ================= AUDIT =================

        public Guid? UpdatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        // ================= SNAPSHOT DATA =================

        [StringLength(100, ErrorMessage = "RestaurantAnameLength")]
        public string? RestaurantAname { get; set; }

        [StringLength(100, ErrorMessage = "RestaurantEnameLength")]
        public string? RestaurantEname { get; set; }

        [StringLength(100, ErrorMessage = "FirstNameLength")]
        public string? FirstName { get; set; }

        [StringLength(100, ErrorMessage = "LastNameLength")]
        public string? LastName { get; set; }

        [StringLength(20, ErrorMessage = "PhoneLength")]
        public string? Phone { get; set; }

        [StringLength(100, ErrorMessage = "UserNameLength")]
        public string? UserName { get; set; }

        [StringLength(200, ErrorMessage = "EmailLength")]
        public string? Email { get; set; }

        [StringLength(200, ErrorMessage = "AddressLength")]
        public string? FullAaddress { get; set; }

        [StringLength(200, ErrorMessage = "AddressLength")]
        public string? FullEaddress { get; set; }

        [StringLength(100, ErrorMessage = "DriverAnameLength")]
        public string? DriverAname { get; set; }

        [StringLength(100, ErrorMessage = "DriverEnameLength")]
        public string? DriverEname { get; set; }

        // ================= CHILDREN =================

        public List<OrderItemDto> Items { get; set; }
    }
}