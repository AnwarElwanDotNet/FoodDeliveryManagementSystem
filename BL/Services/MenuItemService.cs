using AutoMapper;
using BL.Contract;
using BL.Dtos;
using DAL.Contracts;
using Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace BL.Services
{
    public class MenuItemService : BaseService<TbMenuItem, MenuItemDto>, IMenuItem
    {
        private readonly IViewRepository<VwMenuItem> _viewRepository;
        private readonly IImage _imageService;
        private readonly ITableRepository<TbMenuItemOption> _menuItemOptionRepo;
        private readonly ITableRepository<TbOption> _optionRepo;
        private readonly ITableRepository<TbMenuItem> _menuItemRepo;
        private readonly ITableRepository<TbCategory> _CategoryRepo;
        private readonly ITableRepository<TbRestaurant> _RestaurantRepo;
        private readonly IUserService _userService;
        private readonly ITableRepository<TbOrderItem> _orderItemRepo;
        public MenuItemService(
            ITableRepository<TbMenuItem> repo,
            IMapper mapper,
            IViewRepository<VwMenuItem> viewRepository,
            ITableRepository<TbOption> optionRepo,
            IImage imageService,
            ITableRepository<TbCategory> tableRepository,
            ITableRepository<TbRestaurant> RestauranRepo,
            ITableRepository<TbMenuItemOption> menuItemOptionRepo, IUserService userService, ITableRepository<TbOrderItem> orderItemRepo)
            : base(repo, mapper, userService)
        {
            _viewRepository = viewRepository;
            _imageService = imageService;
            _menuItemOptionRepo = menuItemOptionRepo;
            _optionRepo = optionRepo;
            _menuItemRepo = repo;
            _CategoryRepo = tableRepository;
            _RestaurantRepo = RestauranRepo;
            _userService = userService;
            _orderItemRepo = orderItemRepo;
        }

        // ================= LIST =================
        public async Task<List<MenuItemListDto>> GetAllWithImagesAsync()
        {
            var menuItems = await _viewRepository.GetAllAsync();
            var images = await _imageService.GetAllAsync();

            var imageMap = images
                .Where(x => x.EntityType == ImageType.MenuItem && x.IsMain)
                .ToDictionary(x => x.EntityId);

            return menuItems.Select(x =>
            {
                imageMap.TryGetValue(x.Id, out var img);

                return new MenuItemListDto
                {
                    Id = x.Id,
                    MenuItemAname = x.MenuItemAname,
                    MenuItemEname = x.MenuItemEname,
                    Price = x.Price,
                    CategoryId = x.CategoryId,
                    RestaurantId = x.RestaurantId,
                    CategoryAname = x.CategoryAname,
                    CategoryEname = x.CategoryEname,
                    RestaurantAname = x.RestaurantAname,
                    RestaurantEname = x.RestaurantEname,
                    CreatedDate = x.CreatedDate,
                    OptionsCount = x.OptionsCount,
                    ImageUrl = img?.ImageUrl ?? "/images/no-image.png"
                };
            }).ToList();
        }

        // ================= EDIT =================
        public async Task<MenuItemDto?> GetForEditAsync(Guid id)
        {
            var entity = await _menuItemRepo.GetByIdAsync(id);
            if (entity == null) return null;

            var options = await _optionRepo.GetAllAsync();
            var menuItemOptions = await _menuItemOptionRepo.GetAllAsync();
            var images = await _imageService.GetAllAsync();

            var dto = new MenuItemDto
            {
                Id = entity.Id,
                MenuItemAname = entity.MenuItemAname,
                MenuItemEname = entity.MenuItemEname,
                Price = entity.Price,
                CategoryId = entity.CategoryId,
                RestaurantId = entity.RestaurantId
            };

            dto.ImageUrl = images
                .FirstOrDefault(x =>
                    x.EntityId == id &&
                    x.EntityType == ImageType.MenuItem &&
                    x.IsMain
                )?.ImageUrl;

            var selectedMap = menuItemOptions
                .Where(x => x.MenuItemId == id)
                .ToDictionary(x => x.OptionId, x => x.ExtraPrice);

            dto.Options = options.Select(opt => new MenuItemOptionDto
            {
                OptionId = opt.Id,
                OptionAname = opt.Name,
                OptionEname = opt.Name,
                IsSelected = selectedMap.ContainsKey(opt.Id),
                ExtraPrice = selectedMap.TryGetValue(opt.Id, out var price) ? price : 0
            }).ToList();

            return dto;
        }

        // ================= SAVE (FULL OPTIMIZED VERSION) =================
        public async Task<Guid> SaveAsync(MenuItemDto dto, IFormFile? image)
        {
            var nameA = dto.MenuItemAname?.Trim();
            var nameE = dto.MenuItemEname?.Trim();

            if (string.IsNullOrWhiteSpace(nameA) ||
                string.IsNullOrWhiteSpace(nameE))
                return Guid.Empty;

            if (dto.Price <= 0)
                return Guid.Empty;

            var category = await _CategoryRepo.GetFirstOrDefaultAsync(x =>
                x.Id == dto.CategoryId &&
                x.CurrentState == (int)RecordStatus.Active);

            if (category == null)
                return Guid.Empty;

            var restaurant = await _RestaurantRepo.GetFirstOrDefaultAsync(x =>
                x.Id == dto.RestaurantId &&
                x.CurrentState == (int)RecordStatus.Active);

            if (restaurant == null)
                return Guid.Empty;

            Guid id;

            // ================= CREATE =================
            if (dto.Id == Guid.Empty)
            {
                var duplicate = await _menuItemRepo.GetFirstOrDefaultAsync(x =>
                    x.RestaurantId == dto.RestaurantId &&
                    x.CurrentState == (int)RecordStatus.Active &&
                    (x.MenuItemAname == nameA || x.MenuItemEname == nameE));

                if (duplicate != null)
                    return Guid.Empty;

                id = await AddAsync(dto);
            }
            // ================= UPDATE =================
            else
            {
                var entity = await _menuItemRepo.GetByIdAsync(dto.Id);

                if (entity == null ||
                    entity.CurrentState == (int)RecordStatus.Deleted)
                    return Guid.Empty;

                var duplicate = await _menuItemRepo.GetFirstOrDefaultAsync(x =>
                    x.Id != dto.Id &&
                    x.RestaurantId == dto.RestaurantId &&
                    x.CurrentState == (int)RecordStatus.Active &&
                    (x.MenuItemAname == nameA || x.MenuItemEname == nameE));

                if (duplicate != null)
                    return Guid.Empty;

                entity.MenuItemAname = nameA;
                entity.MenuItemEname = nameE;
                entity.Price = dto.Price;
                entity.CategoryId = dto.CategoryId;
                entity.RestaurantId = dto.RestaurantId;
                entity.UpdatedDate = DateTime.UtcNow;

                await _menuItemRepo.UpdateAsync(entity);

                id = entity.Id;
            }

            // ================= OPTIONS =================
            var existingOptions = await _menuItemOptionRepo.GetAllAsync();

            var oldOptions = existingOptions
                .Where(x => x.MenuItemId == id)
                .ToList();

            foreach (var opt in oldOptions)
                await _menuItemOptionRepo.DeleteAsync(opt.Id);
            var userId = _userService.GetLoggedInUser();

            if (dto.Options?.Any() == true)
            {
                var selectedOptions = dto.Options
                    .Where(x => x.IsSelected && x.ExtraPrice >= 0)
                    .GroupBy(x => x.OptionId)
                    .Select(x => x.First());

                foreach (var opt in selectedOptions)
                {
                    await _menuItemOptionRepo.AddAsync(new TbMenuItemOption
                    {
                        MenuItemId = id,
                        OptionId = opt.OptionId,
                        ExtraPrice = opt.ExtraPrice,

                    }, userId);
                }
            }

            // ================= IMAGE =================
            if (image != null && image.Length > 0)
            {
                await _imageService.UploadAsync(
                    image,
                    id,
                    ImageType.MenuItem,
                    true);
            }

            return id;
        }
        public async Task<List<MenuItemListDto>> GetPopularItemsAsync(double userLat, double userLng, int count = 5)
        {
            var allImages = await _imageService.GetAllAsync();
            var mainImages = allImages
                .Where(x => x.EntityType == ImageType.MenuItem && x.IsMain)
                .ToDictionary(x => x.EntityId, x => x.ImageUrl);

            var query = _viewRepository.GetTable()
                .Join(_orderItemRepo.GetTable(), vw => vw.Id, oi => oi.MenuItemId, (vw, oi) => new { vw, oi });


            var popularItems = await query
                .GroupBy(x => x.vw.Id)
                .OrderByDescending(g => g.Sum(x => x.oi.Quantity))
                .Take(count)
                .Select(g => g.First().vw)
                .ToListAsync();

            return popularItems.Select(x => new MenuItemListDto
            {
                Id = x.Id,
                MenuItemAname = x.MenuItemAname,
                MenuItemEname = x.MenuItemEname,
                Price = x.Price,
                CategoryId = x.CategoryId,
                CategoryAname = x.CategoryAname,
                CategoryEname = x.CategoryEname,
                RestaurantId = x.RestaurantId,
                RestaurantAname = x.RestaurantAname,
                RestaurantEname = x.RestaurantEname,
                ImageUrl = mainImages.TryGetValue(x.Id, out var url) ? url : "/images/no-image.png"
            }).ToList();
        }
    }


}