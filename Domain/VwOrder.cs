using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class VwOrder
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public Guid RestaurantId { get; set; }
        public OrderStatus Status { get; set; }

        public Guid? DriverId { get; set; }

        public Guid? AddressId { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public decimal SubTotal { get; set; }

        public decimal DeliveryFee { get; set; }

        public decimal TotalPrice { get; set; }

        public DateTime? AcceptedAt { get; set; }

        public DateTime? PreparingAt { get; set; }

        public DateTime? PickedUpAt { get; set; }

        public DateTime? DeliveredAt { get; set; }

        public Guid? UpdatedBy { get; set; }

        public int CurrentState { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? RestaurantAname { get; set; }

        public string? RestaurantEname { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Phone { get; set; }

        public string? UserName { get; set; }

        public string? Email { get; set; }

        public string? FullAaddress { get; set; }

        public string? FullEaddress { get; set; }

        public string? DriverAname { get; set; }

        public string? DriverEname { get; set; }
    }
}
