using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Contract
{
    public interface IMenuItem : IBaseService<TbMenuItem,MenuItemDto>
    {
        Task<List<MenuItemListDto>> GetAllWithImagesAsync();
        Task<MenuItemDto?> GetForEditAsync(Guid id);
        Task<Guid> SaveAsync(MenuItemDto dto, IFormFile? image);
        Task<List<MenuItemListDto>> GetPopularItemsAsync(double userLat, double userLng, int count = 5);


    }
}
