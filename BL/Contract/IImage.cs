using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Contract
{
    public interface IImage : IBaseService<TbImage, ImageDto>
    {
        Task<string> UploadAsync(
            IFormFile file,
            Guid entityId,
            ImageType entityType,
            bool isMain = false);

        // 🔥 Get ONLY images for specific entity (optimized)
        Task<List<TbImage>> GetByEntityAsync(
            ImageType entityType,
            Guid entityId);

        // 🔥 Get main image only (optimized single query)
        Task<TbImage?> GetMainImageAsync(
            ImageType entityType,
            Guid entityId);

    }
}
