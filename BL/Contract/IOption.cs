using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Contract
{
    public interface IOption : IBaseService<TbOption,OptionDto>
    {
        Task<Guid> SaveAsync(OptionDto dto);

    }
}
