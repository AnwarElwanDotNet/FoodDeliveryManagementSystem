using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class TbOrder : BaseTable
    {
        public TbOrder()
        {
            TbOrderItem = new HashSet<TbOrderItem>();
            TbPayment = new HashSet<TbPayment>();
            TbRating = new HashSet<TbRating>();
        }
        public Guid UserId { get; set; }
        public Guid RestaurantId { get; set; }
        public Guid? DriverId { get; set; }
        public Guid AddressId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public decimal SubTotal { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal TotalPrice { get; set; }


        public DateTime? AcceptedAt { get; set; }
        public DateTime? PreparingAt { get; set; }
        public DateTime? PickedUpAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public OrderStatus Status { get; set; }
        public virtual TbDriver? TbDriver { get; set; }
        public virtual TbAddress? TbAddress { get; set; }
        public virtual TbRestaurant? TbRestaurant { get; set; }
        public virtual ICollection<TbOrderItem>? TbOrderItem { get; set; }
        public virtual ICollection<TbPayment>? TbPayment { get; set; }
        public virtual ICollection<TbRating>? TbRating { get; set; }


    }
}
