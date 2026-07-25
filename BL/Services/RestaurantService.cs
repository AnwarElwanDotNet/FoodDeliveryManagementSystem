using AutoMapper;
using BL.Contract;
using BL.Dtos;
using BL.Helpers;
using DAL.Contracts;
using Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
namespace BL.Services
{
    public class RestaurantService : BaseService<TbRestaurant, RestaurantDto>, IRestaurant
    {
        private readonly ITableRepository<TbRestaurant> _repo;
        private readonly IMapper _mapper;
        private readonly IImage _imageService;
        private readonly IUserService _userService;
        private readonly ITableRepository<TbAddress> _addressRepo;
        public RestaurantService(
            ITableRepository<TbRestaurant> repo,
            IMapper mapper,
            IImage imageService, IUserService userService, ITableRepository<TbAddress> address
        ) : base(repo, mapper, userService)
        {
            _repo = repo;
            _mapper = mapper;
            _imageService = imageService;
            _userService = userService;
            _addressRepo = address;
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
                var duplicate = await _repo.GetFirstOrDefaultAsync(x =>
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
                    Latitude = dto.Latitude,
                    Longitude = dto.Longitude,
                    CreatedDate = DateTime.UtcNow,
                    CurrentState = (int)RecordStatus.Active
                };
                var userId = _userService.GetLoggedInUser();
                await _repo.AddAsync(entity, userId);
            }

            // ================= UPDATE =================
            else
            {
                entity = await _repo.GetByIdAsync(dto.Id);

                if (entity == null || entity.CurrentState == (int)RecordStatus.Deleted)
                    return Guid.Empty;

                var duplicate = await _repo.GetFirstOrDefaultAsync(x =>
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
                entity.Latitude = dto.Latitude;
                entity.Longitude = dto.Longitude;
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


        public async Task<PagedResult<RestaurantListDto>> GetNearbyRestaurantsAsync(
     double userLat,
     double userLng,
     int page = 1,
     int pageSize = 20)
        {
            var userId = _userService.GetLoggedInUser();

            var userAddress = await _addressRepo.GetFirstOrDefaultAsync(a =>
                a.UserId == userId &&
                a.CurrentState == (int)RecordStatus.Active
            );

            // ================= FINAL LOCATION SOURCE (FIXED) =================
            double finalLat;
            double finalLng;

            if (userAddress != null &&
                GeoHelper.IsValidCoordinate(userAddress.Latitude, userAddress.Longitude))
            {
                finalLat = userAddress.Latitude;
                finalLng = userAddress.Longitude;
            }
            else
            {
                if (!GeoHelper.IsValidCoordinate(userLat, userLng))
                {
                    return new PagedResult<RestaurantListDto>
                    {
                        Data = new List<RestaurantListDto>(),
                        Page = page,
                        PageSize = pageSize,
                        TotalCount = 0,
                        TotalPages = 0
                    };
                }

                finalLat = userLat;
                finalLng = userLng;
            }

            const double radiusKm = 50;

            var images = await _imageService.GetAllAsync();

            var imageMap = images
                .Where(i => i.EntityType == ImageType.Restaurant && i.IsMain)
                .GroupBy(i => i.EntityId)
                .ToDictionary(g => g.Key, g => g.First().ImageUrl);

            var latDelta = radiusKm / 111.0;
            var lngDelta = radiusKm / (111.0 * Math.Cos(finalLat * Math.PI / 180));

            var minLat = finalLat - latDelta;
            var maxLat = finalLat + latDelta;
            var minLng = finalLng - lngDelta;
            var maxLng = finalLng + lngDelta;

            var restaurantList = await _repo.GetTable()
                .AsNoTracking()
                .Where(r =>
                    r.IsActive &&
                    r.IsOpen &&
                    r.Latitude >= minLat && r.Latitude <= maxLat &&
                    r.Longitude >= minLng && r.Longitude <= maxLng)
                .Select(r => new
                {
                    r.Id,
                    r.RestaurantAname,
                    r.RestaurantEname,
                    r.Rating,
                    r.IsOpen,
                    r.IsActive,
                    r.Latitude,
                    r.Longitude
                })
                .ToListAsync();

            if (!restaurantList.Any())
            {
                return new PagedResult<RestaurantListDto>
                {
                    Data = new List<RestaurantListDto>(),
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = 0,
                    TotalPages = 0
                };
            }

            // ================= FIX: NO dynamic =================
            var ranked = new List<RankedRestaurant>();

            foreach (var r in restaurantList)
            {
                var distance = CalculateDistance(finalLat, finalLng, r.Latitude, r.Longitude);

                if (distance <= radiusKm)
                {
                    ranked.Add(new RankedRestaurant
                    {
                        Id = r.Id,
                        RestaurantAname = r.RestaurantAname,
                        RestaurantEname = r.RestaurantEname,
                        IsOpen = r.IsOpen,
                        IsActive = r.IsActive,
                        Latitude = r.Latitude,
                        Longitude = r.Longitude,
                        Distance = distance
                    });
                }
            }

            ranked.Sort((a, b) => a.Distance.CompareTo(b.Distance));

            var totalCount = ranked.Count;

            var paged = ranked
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x =>
                {
                    imageMap.TryGetValue(x.Id, out var img);

                    return new RestaurantListDto
                    {
                        Id = x.Id,
                        RestaurantAname = x.RestaurantAname,
                        RestaurantEname = x.RestaurantEname,
                        IsOpen = x.IsOpen,
                        IsActive = x.IsActive,
                        ImageUrl = img ?? "/images/no-image.png"
                    };
                })
                .ToList();

            return new PagedResult<RestaurantListDto>
            {
                Data = paged,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }
        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            if (!GeoHelper.IsValidCoordinate(lat1, lon1) || !GeoHelper.IsValidCoordinate(lat2, lon2))
                return double.MaxValue;

            const double R = 6371;

            var dLat = (lat2 - lat1) * Math.PI / 180;
            var dLon = (lon2 - lon1) * Math.PI / 180;

            var a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Math.PI / 180) *
                Math.Cos(lat2 * Math.PI / 180) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return R * c;
        }

        public async Task<RestaurantDetailsDto?> GetRestaurantDetailsAsync(Guid restaurantId)
        {
            // ================= VALIDATION =================
            if (restaurantId == Guid.Empty)
                return null;

            // ================= FETCH RESTAURANT (WITH RELATIONS) =================
            var restaurant = await _repo
                .GetTable()
                .Include(r => r.TbMenuItem)
                    .ThenInclude(m => m.TbMenuItemOption)
                        .ThenInclude(o => o.TbOption)
                .Include(r => r.TbRestaurantCategory)
                    .ThenInclude(rc => rc.TbCategory)
                .Include(r => r.TbRating)
                .FirstOrDefaultAsync(r => r.Id == restaurantId);

            // ================= VALIDATION =================
            if (restaurant is null ||
                restaurant.CurrentState == (int)RecordStatus.Deleted ||
                !restaurant.IsActive)
                return null;

            // ================= RESTAURANT IMAGES =================
            var restaurantImagesQuery = await _imageService
                .GetByEntityAsync(ImageType.Restaurant, restaurantId);

            var restaurantImages = restaurantImagesQuery
                .OrderBy(i => i.DisplayOrder)
                .Select(i => i.ImageUrl)
                .ToList();

            var mainImage = restaurantImagesQuery
                .OrderByDescending(i => i.IsMain)
                .ThenBy(i => i.DisplayOrder)
                .Select(i => i.ImageUrl)
                .FirstOrDefault();

            // ================= MENU ITEM IMAGES (FIXED) =================
            var menuItemIds = restaurant.TbMenuItem?
                .Select(m => m.Id)
                .ToList() ?? new List<Guid>();

            var menuImageMap = new Dictionary<Guid, string>();

            foreach (var menuItemId in menuItemIds)
            {
                var menuItemImage = await _imageService
                    .GetMainImageAsync(ImageType.MenuItem, menuItemId);

                if (menuItemImage != null)
                    menuImageMap[menuItemId] = menuItemImage.ImageUrl;
            }

            // ================= CATEGORIES =================
            var categories = restaurant.TbRestaurantCategory?
                .Where(rc => rc?.TbCategory != null)
                .Select(rc => new CategoryDto
                {
                    Id = rc.TbCategory!.Id,
                    CategoryAname = rc.TbCategory.CategoryAname,
                    CategoryEname = rc.TbCategory.CategoryEname,
                    ImageUrl = null
                })
                .Distinct()
                .ToList()
                ?? new List<CategoryDto>();

            // ================= MENU ITEMS =================
            var menuItems = restaurant.TbMenuItem?
                .Where(mi => mi.CurrentState == (int)RecordStatus.Active)
                .Select(mi => new MenuItemDetailsDto
                {
                    Id = mi.Id,
                    MenuItemAname = mi.MenuItemAname,
                    MenuItemEname = mi.MenuItemEname,
                    Price = mi.Price,
                    CategoryId = mi.CategoryId,
                    ImageUrl = menuImageMap.TryGetValue(mi.Id, out var img) ? img : null,

                    Options = mi.TbMenuItemOption?
                        .Where(o => o?.TbOption != null)
                        .Select(o => new MenuItemOptionDto
                        {
                            Id = o.Id,
                            MenuItemId = mi.Id,
                            OptionId = o.OptionId,
                            OptionAname = o.TbOption!.Name,
                            OptionEname = o.TbOption.Name,
                            ExtraPrice = o.ExtraPrice,
                            IsSelected = false,
                            ImageUrl = null
                        })
                        .ToList()
                        ?? new List<MenuItemOptionDto>()
                })
                .ToList()
                ?? new List<MenuItemDetailsDto>();

            // ================= RATINGS =================
            var ratings = restaurant.TbRating ?? new List<TbRating>();

            var totalRatings = ratings.Count;

            var averageRating =
                totalRatings > 0
                    ? (decimal)ratings.Average(r => r.Value)
                    : 0m;

            // ================= REVIEWS =================
            var reviews = ratings
                .Where(r => r.IsAllowed && !string.IsNullOrWhiteSpace(r.Comment))
                .Select(r => new RatingDto
                {
                    Value = r.Value,
                    Comment = r.Comment
                })
                .ToList();

            // ================= FINAL DTO =================
            return new RestaurantDetailsDto
            {
                Id = restaurant.Id,

                // ===== BASIC INFO =====
                RestaurantAname = restaurant.RestaurantAname,
                RestaurantEname = restaurant.RestaurantEname,
                Rating = restaurant.Rating,
                IsOpen = restaurant.IsOpen,
                Latitude = restaurant.Latitude,
                Longitude = restaurant.Longitude,
                OpenTime = restaurant.OpenTime,
                CloseTime = restaurant.CloseTime,
                Address = restaurant.Address,
                Phone = restaurant.Phone,
                LogoUrl = mainImage ?? restaurant.LogoUrl,
                PreparationTimeMinutes = restaurant.PreparationTimeMinutes,
                Description = restaurant.Description,

                // ===== RELATIONS =====
                Categories = categories,
                MenuItems = menuItems,
                Images = restaurantImages,

                // ===== STATS =====
                TotalRatings = totalRatings,
                AverageRating = averageRating,
                Reviews = reviews
            };
        }
    }
}