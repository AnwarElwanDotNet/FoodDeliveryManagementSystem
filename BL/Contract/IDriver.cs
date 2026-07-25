using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Contract
{
    public interface IDriver : IBaseService<TbDriver,DriverDto>
    {
        Task<List<DriverDto>> GetAllWithImagesAsync();
        Task<Guid> SaveAsync(DriverDto dto, IFormFile? image);

        Task<DriverDto?> GetForEditAsync(Guid id);
        Task<List<DriverDto>> GetAvailableDriversWithImagesAsync();


    }
}
