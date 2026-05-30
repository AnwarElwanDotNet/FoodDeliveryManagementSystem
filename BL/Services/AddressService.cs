using AutoMapper;
using BL.Contract;
using BL.Dtos;
using DAL.Contracts;
using DAL.UserModels;
using Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BL.Services
{
    public class AddressService : BaseService<TbAddress, AddressDto>, IAddress
    {
        private readonly ITableRepository<TbAddress> _repo;
        private readonly ITableRepository<TbOrder> _orderRepo;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;
        public AddressService(ITableRepository<TbAddress> repo, IMapper mapper, UserManager<ApplicationUser> userManager, ITableRepository<TbOrder> tableRepository)
            : base(repo, mapper)
        {
            _repo = repo;
            _mapper = mapper;
            _userManager = userManager;
            _orderRepo = tableRepository;
        }

        public async Task<DeleteAddressResult> DeleteAddress(Guid id)
        {
            if (id == Guid.Empty)
                return DeleteAddressResult.NotFound;

            var address = await _repo.GetByIdAsync(id);

            if (address == null)
                return DeleteAddressResult.NotFound;

            if (address.CurrentState == 0)
                return DeleteAddressResult.AlreadyDeleted;

            var hasActiveOrders = await _orderRepo.GetFirstOrDefault(
                o => o.AddressId == id &&
                     o.Status != OrderStatus.Delivered &&
                     o.Status != OrderStatus.Cancelled
            );

            if (hasActiveOrders != null)
                return DeleteAddressResult.HasActiveOrders;

            await ChangeStatus(address.Id, (int)RecordStatus.Deleted);

            return DeleteAddressResult.Success;
        }

        public async Task<List<AddressDto>> GetAddressByUserId(Guid userId)
        {
            var address = await _repo.GetList(a => a.UserId == userId);
            return _mapper.Map<List<TbAddress>, List<AddressDto>>(address);
        }


        public async Task<List<UserAddressDto>> GetAllAddress()
        {
            var addresses = await _repo.GetAllAsync();
            var users = await _userManager.Users.ToListAsync();

            var result = (from a in addresses
                          join u in users on a.UserId equals u.Id
                          select new UserAddressDto
                          {
                              Id = a.Id,
                              FullAaddress = a.FullAaddress,
                              FullEaddress = a.FullEaddress,
                              Latitude = a.Latitude,
                              Longitude = a.Longitude,
                              UserName = u.UserName ?? ""
                          }).ToList();

            return result;
        }
    }
}
