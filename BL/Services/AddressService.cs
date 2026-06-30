using AutoMapper;
using BL.Contract;
using BL.Dtos;
using BL.Helpers;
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
        private readonly IUserService _userService;
        public AddressService(ITableRepository<TbAddress> repo, IMapper mapper, UserManager<ApplicationUser>
            userManager, ITableRepository<TbOrder> tableRepository, IUserService userService)
            : base(repo, mapper, userService)
        {
            _repo = repo;
            _mapper = mapper;
            _userManager = userManager;
            _orderRepo = tableRepository;
            _userService = userService;
        }

        public async Task<Guid> addAddress(AddressDto dto)
        {
            if (dto == null)
                return Guid.Empty;

            var fullaAddress = dto.FullAaddress?.Trim();
            var fulleAddress = dto.FullEaddress?.Trim();

            // 🔴 VALIDATION 1: required fields
            if (string.IsNullOrWhiteSpace(fullaAddress) ||
                string.IsNullOrWhiteSpace(fulleAddress))
                return Guid.Empty;

            // 🔴 VALIDATION 2: GPS MUST be valid
            if (!GeoHelper.IsValidCoordinate(dto.Latitude, dto.Longitude))
                return Guid.Empty;

            Guid id = Guid.Empty;

            // ================= CREATE =================
            if (dto.Id == Guid.Empty)
            {
                // ✅ بيشيك بس على عناوين الـ user نفسه
                dto.UserId = _userService.GetLoggedInUser();

                var duplicate = await _repo.GetFirstOrDefault(a =>
                    a.UserId == dto.UserId &&
                    (a.FullAaddress == fullaAddress ||
                     a.FullEaddress == fulleAddress) &&
                    a.CurrentState == (int)RecordStatus.Active);

                if (duplicate != null)
                    return Guid.Empty;
                id = await AddAsync(dto);
            }
            // ================= UPDATE =================
            else
            {
                var existing = await _repo.GetByIdAsync(dto.Id);

                if (existing == null ||
                    existing.CurrentState == (int)RecordStatus.Deleted)
                    return Guid.Empty;

                var duplicate = await _repo.GetFirstOrDefault(a =>
      a.Id != dto.Id &&
      a.UserId == existing.UserId &&  // أضف السطر ده
      (a.FullAaddress == fullaAddress ||
       a.FullEaddress == fulleAddress) &&
      a.CurrentState == (int)RecordStatus.Active);

                if (duplicate != null)
                    return Guid.Empty;

                // ensure GPS still valid on update
                if (!GeoHelper.IsValidCoordinate(dto.Latitude, dto.Longitude))
                    return Guid.Empty;

                id = dto.Id;
                await UpdateAsync(dto);
            }

            return id;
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

        public async Task<AddressDto?> GetAddressByUserIdAsync(Guid userId)
        {
            if (userId == Guid.Empty)
                return null;

            var address = await _repo.GetFirstOrDefault(a =>
                a.UserId == userId &&
                a.CurrentState == (int)RecordStatus.Active
            );

            if (address == null)
                return null;

            return _mapper.Map<AddressDto>(address);
        }

        public async Task<List<UserAddressDto>> GetUserAddressListAsync(Guid userId)
        {
            var addresses = await _repo.GetList(a => a.UserId == userId);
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
