using AutoMapper;
using BL.Contract;
using BL.Dtos;
using DAL.Contracts;
using Domain;

namespace BL.Services
{
    public class OptionService : BaseService<TbOption, OptionDto>, IOption
    {
        private readonly ITableRepository<TbOption> _optionRepo;
        private readonly IUserService _userService;
        public OptionService(
            ITableRepository<TbOption> repo,
            IMapper mapper,IUserService userService)
            : base(repo, mapper, userService)
        {
            _optionRepo = repo;
            _userService = userService;
        }

        // ===================== SAVE =====================
        public async Task<Guid> SaveAsync(OptionDto dto)
        {
            if (dto == null)
                return Guid.Empty;

            var name = dto.Name?.Trim();

            if (string.IsNullOrWhiteSpace(name))
                return Guid.Empty;

            // ===================== CREATE =====================
            if (dto.Id == Guid.Empty)
            {
                var exists = await _optionRepo.GetFirstOrDefaultAsync(x =>
                    x.Name == name &&
                    x.CurrentState == (int)RecordStatus.Active);

                if (exists != null)
                    return Guid.Empty;

                var newEntity = new TbOption
                {
                    Name = name,
                    CurrentState = (int)RecordStatus.Active,
                    CreatedDate = DateTime.UtcNow
                };
                var userId = _userService.GetLoggedInUser();
                await _optionRepo.AddAsync(newEntity, userId);

                return newEntity.Id;
            }

            // ===================== UPDATE =====================
            var entity = await _optionRepo.GetByIdAsync(dto.Id);

            if (entity == null || entity.CurrentState == (int)RecordStatus.Deleted)
                return Guid.Empty;

            var duplicate = await _optionRepo.GetFirstOrDefaultAsync(x =>
                x.Id != dto.Id &&
                x.Name == name &&
                x.CurrentState == (int)RecordStatus.Active);

            if (duplicate != null)
                return Guid.Empty;

            entity.Name = name;
            entity.UpdatedDate = DateTime.UtcNow;

            await _optionRepo.UpdateAsync(entity);

            return entity.Id;
        }
    }
}