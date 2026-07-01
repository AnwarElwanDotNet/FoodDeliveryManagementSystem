using AutoMapper;
using BL.Contract;
using DAL.Contracts;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BL.Services
{
    public class BaseService<T, DTO> : IBaseService<T, DTO> where T : BaseTable
    {
        // هذه الطبقة تحتوي على منطق الأعمال وتتعامل مع البيانات.
        // أهم الموديولات:
        // - ITableRepository: واجهة للتفاعل مع قاعدة البيانات.
        // - IMapper: لتحويل الكائنات بين الطبقات.
        // - IUserService: واجهة لخدمات المستخدم.
    {
        // تواصل الطبقات:
        // - طبقة الواجهة (UI) تتواصل مع طبقة التحكم (WebApi).
        // - طبقة التحكم تتواصل مع طبقة الأعمال (BL) من خلال واجهات مثل IBaseService.
        // - طبقة الأعمال تتواصل مع طبقة البيانات (DAL) من خلال واجهات مثل ITableRepository.
    {
        private readonly ITableRepository<T> _repo;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;


        public BaseService(ITableRepository<T> repo, IMapper mapper, IUserService userService)
        {
            _repo = repo;
            _mapper = mapper;
            _userService = userService;
        }

        public int AddedItemsCount { get; private set; } = 0;

        // ================= ADD =================
        public async Task<Guid> AddAsync(DTO dto)
        {
            var dbObject = _mapper.Map<DTO, T>(dto);

            dbObject.Id = Guid.NewGuid();
            dbObject.CurrentState = 1;
            dbObject.CreatedDate = DateTime.UtcNow;

            await _repo.AddAsync(dbObject);
            AddedItemsCount++;
            return dbObject.Id;
        }

        // ================= CHANGE STATUS =================
        public async Task<bool> ChangeStatus(Guid id, RecordStatus recordStatus = RecordStatus.Deleted)
        {
            try
            {
                await _repo.ChangeStatusAsync(id, Guid.Empty, RecordStatus.Deleted);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ================= DELETE =================
        public async Task DeleteAsync(Guid id)
        {
            await _repo.DeleteAsync(id);
        }

        // ================= GET ALL (SAFE FILTER LAYER) =================
        public async Task<List<DTO>> GetAllAsync()
        {
            var dbObject = await _repo.GetAllAsync();

            // 🔥 safety layer (مش بيغير لوجيك، بس بيمنع أي 0 يظهر)
            dbObject = dbObject
                .Where(x => x.CurrentState > 0)
                .ToList();

            return _mapper.Map<List<T>, List<DTO>>(dbObject);
        }

        // ================= GET BY ID =================
        public async Task<DTO?> GetByIdAsync(Guid id)
        {
            var dbObject = await _repo.GetByIdAsync(id);

            if (dbObject == null)
                return default;

            return _mapper.Map<T, DTO>(dbObject);
        }



        // ================= UPDATE =================
        public async Task UpdateAsync(DTO dto)
        {
            var entity = _mapper.Map<T>(dto);

            entity.UpdatedDate = DateTime.UtcNow;

            // 🔥 حماية من أي override غير مقصود
            entity.CurrentState = Math.Max(entity.CurrentState, 1);

            await _repo.UpdateAsync(entity);
        }
    }
}
