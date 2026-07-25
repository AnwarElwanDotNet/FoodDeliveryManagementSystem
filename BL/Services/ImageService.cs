using AutoMapper;
using BL.Contract;
using BL.Dtos;
using DAL.Contracts;
using Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace BL.Services
{
    public class ImageService : BaseService<TbImage, ImageDto>, IImage
    {
        private readonly ITableRepository<TbImage> _repo;
        private readonly string _webRootPath;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;

        private static readonly HashSet<string> AllowedExtensions =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ".jpg", ".jpeg", ".png", ".webp", ".avif"
            };

        private static readonly HashSet<string> AllowedContentTypes =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "image/jpeg",
                "image/png",
                "image/webp",
                "image/avif"
            };

        public ImageService(
            ITableRepository<TbImage> repo,
            IMapper mapper,
            string webRootPath, IUserService userService
        ) : base(repo, mapper, userService)
        {
            _repo = repo;
            _mapper = mapper;
            _webRootPath = webRootPath;
            _userService = userService;
        }

        public async Task<string> UploadAsync(
            IFormFile file,
            Guid entityId,
            ImageType entityType,
            bool isMain = false)
        {
            // ================= VALIDATION =================

            if (file == null || file.Length == 0)
                throw new Exception("Please upload a valid image.");

            if (file.Length > 10 * 1024 * 1024)
                throw new Exception("Image size must not exceed 10MB.");

            // Content type check (first layer)
            if (string.IsNullOrWhiteSpace(file.ContentType) ||
                !AllowedContentTypes.Contains(file.ContentType.ToLower()))
            {
                throw new Exception("Unsupported image type.");
            }

            // Extension check (second layer - more reliable)
            var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
            {
                throw new Exception("Unsupported image format.");
            }

            // ================= SAFE FILE NAME =================

            var safeFileName = $"{Guid.NewGuid():N}{ext}";
            var folderName = entityType.ToString().ToLowerInvariant();

            var folderPath = Path.Combine(_webRootPath, "images", folderName);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fullPath = Path.Combine(folderPath, safeFileName);

            // ================= SAVE FILE =================

            try
            {
                using var stream = new FileStream(fullPath, FileMode.Create);
                await file.CopyToAsync(stream);
            }
            catch
            {
                throw new Exception("Failed to save image file.");
            }

            // ================= MAIN IMAGE LOGIC =================

            if (isMain)
            {
                var oldMain = await _repo.GetFirstOrDefaultAsync(
                    x => x.EntityId == entityId && x.IsMain);

                if (oldMain != null)
                {
                    oldMain.IsMain = false;
                    await _repo.UpdateAsync(oldMain);
                }
            }

            // ================= DATABASE SAVE =================

            var image = new TbImage
            {
                ImageUrl = $"/images/{folderName}/{safeFileName}",
                EntityId = entityId,
                EntityType = entityType,
                IsMain = isMain,
                CreatedDate = DateTime.UtcNow,
                CurrentState = 1
            };
            var userId = _userService.GetLoggedInUser();

            await _repo.AddAsync(image, userId);

            return image.ImageUrl;
        }


        public async Task<List<TbImage>> GetByEntityAsync(
         ImageType entityType,
         Guid entityId)
        {
            return await _repo.GetListAsync(i =>
                i.EntityType == entityType &&
                i.EntityId == entityId
            );
        }

        public async Task<TbImage?> GetMainImageAsync(
    ImageType entityType,
    Guid entityId)
        {
            return await _repo.GetFirstOrDefaultAsync(i =>
                i.EntityType == entityType &&
                i.EntityId == entityId &&
                i.IsMain
            );
        }
    }
}