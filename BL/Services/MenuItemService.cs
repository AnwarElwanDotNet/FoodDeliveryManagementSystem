using AutoMapper;
using BL.Contract;
using BL.Dtos;
using DAL.Contracts;
using Domain;
using Microsoft.AspNetCore.Http;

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

        public MenuItemService(
            ITableRepository<TbMenuItem> repo,
            IMapper mapper,
            IViewRepository<VwMenuItem> viewRepository,
            ITableRepository<TbOption> optionRepo,
            IImage imageService,
            ITableRepository<TbCategory> tableRepository,
            ITableRepository<TbRestaurant> RestauranRepo,
            ITableRepository<TbMenuItemOption> menuItemOptionRepo,IUserService userService)
            : base(repo, mapper, userService)
        {
            _viewRepository = viewRepository;
            _imageService = imageService;
            _menuItemOptionRepo = menuItemOptionRepo;
            _optionRepo = optionRepo;
            _menuItemRepo = repo;
            _CategoryRepo = tableRepository;
            _RestaurantRepo = RestauranRepo;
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

    var category = await _CategoryRepo.GetFirstOrDefault(x =>
        x.Id == dto.CategoryId &&
        x.CurrentState == (int)RecordStatus.Active);

    if (category == null)
        return Guid.Empty;

    var restaurant = await _RestaurantRepo.GetFirstOrDefault(x =>
        x.Id == dto.RestaurantId &&
        x.CurrentState == (int)RecordStatus.Active);

    if (restaurant == null)
        return Guid.Empty;

    Guid id;

    // ================= CREATE =================
    if (dto.Id == Guid.Empty)
    {
        var duplicate = await _menuItemRepo.GetFirstOrDefault(x =>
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

        var duplicate = await _menuItemRepo.GetFirstOrDefault(x =>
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
                ExtraPrice = opt.ExtraPrice
            });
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
    }
}