using AutoMapper;
using BL.Contract;
using BL.Dtos;
using DAL.Contracts;
using Domain;
using Microsoft.AspNetCore.Http;

namespace BL.Services
{
    public class RestaurantService : BaseService<TbRestaurant, RestaurantDto>, IRestaurant
    {
        private readonly ITableRepository<TbRestaurant> _repo;
        private readonly IMapper _mapper;
        private readonly IImage _imageService;

        public RestaurantService(
            ITableRepository<TbRestaurant> repo,
            IMapper mapper,
            IImage imageService
        ) : base(repo, mapper)
        {
            _repo = repo;
            _mapper = mapper;
            _imageService = imageService;
        }

        // ===================== GET ALL WITH IMAGES =====================
        public async Task<List<RestaurantListDto>> GetAllWithImagesAsync()
        {
            var restaurants = await _repo.GetAllAsync();
            var images = await _imageService.GetAllAsync();

            var imageMap = images
                .Where(i => i.EntityType == ImageType.Restaurant && i.IsMain)
                .GroupBy(i => i.EntityId)
                .ToDictionary(g => g.Key, g => g.First().ImageUrl);

            return restaurants.Select(r => new RestaurantListDto
            {
                Id = r.Id,
                RestaurantAname = r.RestaurantAname,
                RestaurantEname = r.RestaurantEname,
                Rating = r.Rating,
                IsOpen = r.IsOpen,
                IsActive = r.IsActive,
                ImageUrl = imageMap.TryGetValue(r.Id, out var img)
                    ? img
                    : "/images/no-image.png"
            }).ToList();
        }

        // ===================== GET FOR EDIT =====================
        public async Task<RestaurantDto?> GetForEditAsync(Guid id)
        {
            var restaurant = await _repo.GetByIdAsync(id);

            if (restaurant == null || restaurant.CurrentState == (int)RecordStatus.Deleted)
                return null;

            var dto = _mapper.Map<RestaurantDto>(restaurant);

            var images = await _imageService.GetAllAsync();

            dto.ImageUrl = images
                .FirstOrDefault(x =>
                    x.EntityId == id &&
                    x.EntityType == ImageType.Restaurant &&
                    x.IsMain
                )?.ImageUrl;

            return dto;
        }

        // ===================== SAVE (FIXED + BUSINESS VALIDATION) =====================
        public async Task<Guid> SaveAsync(RestaurantDto dto, IFormFile? image)
        {
            if (dto == null)
                return Guid.Empty;

            var nameA = dto.RestaurantAname?.Trim();
            var nameE = dto.RestaurantEname?.Trim();

            // ================= VALIDATION =================
            if (string.IsNullOrWhiteSpace(nameA) ||
                string.IsNullOrWhiteSpace(nameE))
                return Guid.Empty;

            if (dto.Rating < 0 || dto.Rating > 5)
                return Guid.Empty;

            TbRestaurant entity;

            // ================= CREATE =================
            if (dto.Id == Guid.Empty)
            {
                var duplicate = await _repo.GetFirstOrDefault(x =>
                    x.CurrentState == (int)RecordStatus.Active &&
                    (x.RestaurantAname == nameA || x.RestaurantEname == nameE));

                if (duplicate != null)
                    return Guid.Empty;

                entity = new TbRestaurant
                {
                    Id = Guid.NewGuid(),
                    RestaurantAname = nameA,
                    RestaurantEname = nameE,
                    Rating = dto.Rating,
                    IsOpen = dto.IsOpen,
                    IsActive = dto.IsActive,
                    CreatedDate = DateTime.UtcNow,
                    CurrentState = (int)RecordStatus.Active
                };

                await _repo.AddAsync(entity);
            }

            // ================= UPDATE =================
            else
            {
                entity = await _repo.GetByIdAsync(dto.Id);

                if (entity == null || entity.CurrentState == (int)RecordStatus.Deleted)
                    return Guid.Empty;

                var duplicate = await _repo.GetFirstOrDefault(x =>
                    x.Id != dto.Id &&
                    x.CurrentState == (int)RecordStatus.Active &&
                    (x.RestaurantAname == nameA || x.RestaurantEname == nameE));

                if (duplicate != null)
                    return Guid.Empty;

                entity.RestaurantAname = nameA;
                entity.RestaurantEname = nameE;
                entity.Rating = dto.Rating;
                entity.IsOpen = dto.IsOpen;
                entity.IsActive = dto.IsActive;
                entity.UpdatedDate = DateTime.UtcNow;

                await _repo.UpdateAsync(entity);
            }

            var id = entity.Id;

            // ================= IMAGE =================
            if (image != null && image.Length > 0)
            {
                await _imageService.UploadAsync(
                    image,
                    id,
                    ImageType.Restaurant,
                    true
                );
            }

            return id;
        }
    }
}