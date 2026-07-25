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
    public class CategoryService : BaseService<TbCategory, CategoryDto>, ICategory
    {
        private readonly IImage _imageService;
        private readonly ITableRepository<TbCategory> _repo;
        private readonly IMapper _mapper;

        public CategoryService(
            ITableRepository<TbCategory> repo,
            IMapper mapper,
            IImage imageService, IUserService userService)
            : base(repo, mapper, userService)
        {
            _imageService = imageService;
            _repo = repo;
            _mapper = mapper;
        }

        // ===================== GET ALL WITH IMAGES =====================
        public async Task<List<CategoryDto>> GetAllWithImagesAsync()
        {
            var categories = await _repo.GetListAsync(a => a.CurrentState == (int)RecordStatus.Active);
            var images = await _imageService.GetAllAsync();


            var categoryImages = images
                .Where(i => i.EntityType == ImageType.Category && i.IsMain)
                .GroupBy(i => i.EntityId)
                .ToDictionary(g => g.Key, g => g.First().ImageUrl);

            return categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                CategoryAname = c.CategoryAname,
                CategoryEname = c.CategoryEname,
                ImageUrl = categoryImages.TryGetValue(c.Id, out var img)
                    ? img
                    : null
            }).ToList();
        }

        // ===================== GET FOR EDIT =====================
        public async Task<CategoryDto?> GetForEditAsync(Guid id)
        {
            var category = await _repo.GetByIdAsync(id);

            if (category == null)
                return null;

            if (category.CurrentState == (int)RecordStatus.Deleted)
                return null;


            var dto = _mapper.Map<CategoryDto>(category);

            var images = await _imageService.GetAllAsync();

            var image = images.FirstOrDefault(x =>
                x.EntityId == id &&
                x.EntityType == ImageType.Category &&
                x.IsMain);

            dto.ImageUrl = image?.ImageUrl;

            return dto;
        }

        // ===================== SAVE =====================
        public async Task<Guid> SaveAsync(CategoryDto dto, IFormFile? image)
        {
            Guid id;
            var CategoryAname = dto.CategoryAname;
            var CategoryEname = dto.CategoryEname;

            if (dto.Id == Guid.Empty)
            {


                var GetCartgory = await _repo.GetFirstOrDefaultAsync(a =>
                    (a.CategoryAname == CategoryAname ||
                     a.CategoryEname == CategoryEname)
                    && a.CurrentState == (int)RecordStatus.Active
                );

                if (GetCartgory != null)
                {
                    return Guid.Empty;
                }
                id = await AddAsync(dto);
            }
            else
            {
                var GetCategory = await _repo.GetFirstOrDefaultAsync(a => a.Id == dto.Id);
                if (GetCategory == null)
                {
                    return Guid.Empty;
                }
                if (GetCategory.CurrentState == (int)RecordStatus.Deleted)
                {
                    return Guid.Empty;
                }
                var CheckDuplicate = await _repo.GetFirstOrDefaultAsync(a =>
                     (a.CategoryAname == CategoryAname ||
                      a.CategoryEname == CategoryEname) && a.Id != dto.Id
                     && a.CurrentState == (int)RecordStatus.Active
                     );
                if (CheckDuplicate != null)
                {
                    return Guid.Empty;
                }
                id = dto.Id;
                await UpdateAsync(dto);
            }

            if (image is not null && image.Length > 0)
            {
                await _imageService.UploadAsync(
                    image,
                    id,
                    ImageType.Category,
                    true
                );
            }

            return id;

        }

        // ===================== GET PROMOTIONAL BANNERS =====================
        public async Task<List<CategoryDto>> GetPromotionalBannersAsync(int count = 3)
        {
            var allCategoriesWithImages = await GetAllWithImagesAsync();

            return allCategoriesWithImages.Take(count).ToList();
        }
    }
}