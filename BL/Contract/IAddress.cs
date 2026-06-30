using BL.Dtos;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Contract
{
    public interface IAddress : IBaseService<TbAddress,AddressDto>
    {
        Task<List<AddressDto>> GetAddressByUserId(Guid userId);
        Task<List<UserAddressDto>> GetUserAddressListAsync(Guid userId);
        Task<AddressDto?> GetAddressByUserIdAsync(Guid id);

        Task<List<UserAddressDto>> GetAllAddress();
        Task <DeleteAddressResult>  DeleteAddress(Guid id);
        Task<Guid> addAddress(AddressDto dto);
    }
}
