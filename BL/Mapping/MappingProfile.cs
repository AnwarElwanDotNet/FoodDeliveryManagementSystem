using AutoMapper;
using BL.Dtos;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<TbAddress, AddressDto>().ReverseMap();
            CreateMap<TbAddress, UserAddressDto>().ReverseMap();
            
            CreateMap<TbCart, CartDto>().ReverseMap();
            CreateMap<TbCartItem, CartItemDto>().ReverseMap();
            CreateMap<TbCartItemOption, CartItemOptionDto>().ReverseMap();
            CreateMap<TbCategory, CategoryDto>().ReverseMap();
            CreateMap<TbImage, ImageDto>().ReverseMap();



            CreateMap<TbDriver, DriverDto>().ReverseMap();
            CreateMap<TbMenuItem, MenuItemDto>().ReverseMap();
            CreateMap<TbMenuItem, MenuItemListDto>().ReverseMap();


            CreateMap<TbMenuItemOption, MenuItemOptionDto>().ReverseMap();
            CreateMap<TbOption, OptionDto>().ReverseMap();
            CreateMap<TbOrder, OrderDto>().ReverseMap();
            CreateMap<VwOrder, OrderSummaryDto>();
            CreateMap<VwOrder, OrderDetailsDto>();
            CreateMap<TbOrderItem, OrderItemDto>().ReverseMap();
            CreateMap<TbPayment, PaymentDto>().ReverseMap();
            CreateMap<VwPayment, PaymentResultDto>().ReverseMap();
            CreateMap<TbRating, RatingDto>().ReverseMap();
            CreateMap<VwRating, RatingListDto>().ReverseMap();
            CreateMap<TbRestaurant, RestaurantDto>().ReverseMap();
            CreateMap<TbRestaurant, RestaurantListDto>().ReverseMap();
            CreateMap<TbRestaurantCategory, RestaurantCategoryDto>().ReverseMap();
            CreateMap<TbRefreshTokens, RefreshTokenDto>().ReverseMap();


        }
    }
}
