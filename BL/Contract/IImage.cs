using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Contract
{
    public interface IImage : IBaseService<TbImage,ImageDto>
    {
        Task<string> UploadAsync(
            IFormFile file,
            Guid entityId,
            ImageType entityType,
            bool isMain = false);

    }
}
