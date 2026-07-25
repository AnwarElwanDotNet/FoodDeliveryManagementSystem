using Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL.Dtos
{
    public class OrderDto : BaseDto
    {
        [Required(ErrorMessage = "UserRequired")]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "RestaurantRequired")]
        public Guid RestaurantId { get; set; }

        public Guid? DriverId { get; set; }

        [Required(ErrorMessage = "AddressRequired")]
        public Guid AddressId { get; set; }

        [Range(-90, 90, ErrorMessage = "LatitudeRange")]
        public double Latitude { get; set; }

        [Range(-180, 180, ErrorMessage = "LongitudeRange")]
        public double Longitude { get; set; }

        [Range(0, 1000000, ErrorMessage = "SubTotalRange")]
        public decimal SubTotal { get; set; }

        [Range(0, 100000, ErrorMessage = "DeliveryFeeRange")]
        public decimal DeliveryFee { get; set; }

        [Range(0, 1000000, ErrorMessage = "TotalPriceRange")]
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; }

        public DateTime? AcceptedAt { get; set; }
        public DateTime? PreparingAt { get; set; }
        public DateTime? PickedUpAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
    }
}
