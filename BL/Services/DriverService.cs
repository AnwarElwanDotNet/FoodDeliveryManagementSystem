using AutoMapper;
using BL.Contract;
using BL.Dtos;
using DAL.Contracts;
using Domain;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BL.Services
{
    public class DriverService : BaseService<TbDriver, DriverDto>, IDriver
    {
        private readonly IImage _imageService;
        private readonly ITableRepository<TbDriver> _repo;
        private readonly IMapper _mapper;

        public DriverService(
            ITableRepository<TbDriver> repo,
            IMapper mapper,
            IImage image, IUserService userService
        ) : base(repo, mapper, userService)
        {
            _imageService = image;
            _repo = repo;
            _mapper = mapper;
        }

        // ===================== GET ALL WITH IMAGES (OPTIMIZED) =====================
        public async Task<List<DriverDto>> GetAllWithImagesAsync()
        {
            var drivers = await _repo.GetAllAsync();

            var images = await _imageService.GetAllAsync();

            //  Safe + no duplicate crash
            var driverImages = images
                .Where(i => i.EntityType == ImageType.Driver && i.IsMain)
                .GroupBy(i => i.EntityId)
                .ToDictionary(
                    g => g.Key,
                    g => g.First().ImageUrl
                );

            return drivers.Select(c => new DriverDto
            {
                Id = c.Id,

                DriverAname = c.DriverAname,
                DriverEname = c.DriverEname,
                Phone = c.Phone,

                IsOnline = c.IsOnline,
                IsBusy = c.IsBusy,

                // ================= STATE =================
                CurrentState = !c.IsOnline
                    ? (int)DriverState.Offline
                    : c.IsBusy
                        ? (int)DriverState.Busy
                        : (int)DriverState.Available,

                // ================= LOCATION =================
                LastLocationUpdate = c.LastLocationUpdate,
                CurrentLatitude = c.CurrentLatitude,
                CurrentLongitude = c.CurrentLongitude,

                // ================= IMAGE =================
                ImageUrl = driverImages.TryGetValue(c.Id, out var img)
                    ? img
                    : "/images/no-image.png"
            }).ToList();
        }

        // ===================== GET FOR EDIT =====================
        public async Task<DriverDto?> GetForEditAsync(Guid id)
        {
            var driver = await _repo.GetByIdAsync(id);
            if (driver == null) return null;

            var dto = _mapper.Map<DriverDto>(driver);

            var images = await _imageService.GetAllAsync();

            dto.ImageUrl = images
                .FirstOrDefault(x =>
                    x.EntityId == id &&
                    x.EntityType == ImageType.Driver &&
                    x.IsMain
                )?.ImageUrl;

            return dto;
        }

        // ===================== SAVE =====================
        public async Task<Guid> SaveAsync(DriverDto dto, IFormFile? image)
        {
            Guid id;

            if (dto.UserId == Guid.Empty)
                dto.UserId = null;

            var nameA = dto.DriverAname;
            var nameE = dto.DriverEname;
            var phone = dto.Phone;

            // ================= CREATE =================
            if (dto.Id == Guid.Empty)
            {
                var GetDriver = await _repo.GetFirstOrDefaultAsync(a =>
                    a.DriverAname == nameA ||
                    a.DriverEname == nameE ||
                    a.Phone == phone
                );

                if (GetDriver != null)
                    return Guid.Empty;

                id = await AddAsync(dto);
            }
            // ================= UPDATE =================
            else
            {
                var CheckDriver = await _repo.GetFirstOrDefaultAsync(a => a.Id == dto.Id);

                if (CheckDriver == null)
                    return Guid.Empty;

                if (CheckDriver.CurrentState == (int)RecordStatus.Deleted)
                    return Guid.Empty;

                var CheckDuplicate = await _repo.GetFirstOrDefaultAsync(a =>
          (
              a.Phone == phone
              || (a.DriverAname == nameA && a.DriverEname == nameE)
          )
          && a.Id != dto.Id
          && a.CurrentState == (int)RecordStatus.Active
      );

                if (CheckDuplicate != null)
                    return Guid.Empty;

                id = dto.Id;
                await UpdateAsync(dto);
            }

            // ================= IMAGE =================
            if (image != null && image.Length > 0)
            {
                await _imageService.UploadAsync(
                    image,
                    id,
                    ImageType.Driver,
                    true
                );
            }

            return id;
        }

        // ===================== GET AVAILABLE DRIVERS WITH IMAGES =====================
        public async Task<List<DriverDto>> GetAvailableDriversWithImagesAsync()
        {
            var availableDrivers = await _repo.GetListAsync(d =>
                d.CurrentState == (int)RecordStatus.Active &&
                d.IsOnline == true &&
                d.IsBusy == false
            );

            var images = await _imageService.GetAllAsync();

            var driverImages = images
                .Where(i => i.EntityType == ImageType.Driver && i.IsMain)
                .GroupBy(i => i.EntityId)
                .ToDictionary(g => g.Key, g => g.First().ImageUrl);

            return availableDrivers.Select(c => new DriverDto
            {
                Id = c.Id,
                DriverAname = c.DriverAname,
                ImageUrl = driverImages.TryGetValue(c.Id, out var img) ? img : "/images/no-image.png"
            }).ToList();
        }
    }
}