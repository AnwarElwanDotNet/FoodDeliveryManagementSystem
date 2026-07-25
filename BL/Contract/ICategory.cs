using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Contract
{
    public interface ICategory : IBaseService<TbCategory,CategoryDto>
    {
        Task<List<CategoryDto>> GetAllWithImagesAsync();
        Task<Guid> SaveAsync(CategoryDto dto, IFormFile? image);
        Task<CategoryDto?> GetForEditAsync(Guid id);
        Task<List<CategoryDto>> GetPromotionalBannersAsync(int count = 3);
    }
}
