using BL.Dtos;
using BL.Helpers;
using Domain;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Contract
{
    public interface IRestaurant : IBaseService<TbRestaurant, RestaurantDto>
    {
        Task<List<RestaurantListDto>> GetAllWithImagesAsync();
        Task<RestaurantDto?> GetForEditAsync(Guid id);
        Task<Guid> SaveAsync(RestaurantDto dto, IFormFile? image);
        Task<PagedResult<RestaurantListDto>> GetNearbyRestaurantsAsync(
        double userLat,
        double userLng,
        int page = 1,
        int pageSize = 20);

        Task<RestaurantDetailsDto?> GetRestaurantDetailsAsync(Guid restaurantId);


    }
}
