using AutoMapper;
using BL.Dtos;
using FoodDeliverySystem.Areas.admin.ViewModels;
using FoodDeliverySystem.Areas.Admin.ViewModels;

namespace FoodDeliverySystem.Mapping
{
    public class UiMappingProfile : Profile
    {
        public UiMappingProfile()
        {
        CreateMap<CategoryCreateVM, CategoryDto>().ReverseMap();
        CreateMap<DriverCreateVM, DriverDto>().ReverseMap();
        CreateMap<OrderVM, OrderDto>().ReverseMap();
        CreateMap<RestaurantCreateVM, RestaurantDto>().ReverseMap();
            
        }

    }
}
