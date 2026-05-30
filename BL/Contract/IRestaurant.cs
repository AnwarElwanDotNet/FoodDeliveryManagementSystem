using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Contract
{
    public interface IRestaurant : IBaseService<TbRestaurant,RestaurantDto>
    {
        Task<List<RestaurantListDto>> GetAllWithImagesAsync();
        Task<RestaurantDto?> GetForEditAsync(Guid id);
        Task<Guid> SaveAsync(RestaurantDto dto, IFormFile? image);


    }
}
