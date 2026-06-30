using BL.Dtos;

namespace FoodDeliverySystem.Models
{
    public class HomeViewModel
    {
        public AddressDto Address { get; set; }

        public List<RestaurantListDto> Restaurants { get; set; }
    }
}
