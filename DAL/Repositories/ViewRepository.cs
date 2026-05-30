using DAL.Contracts;
using DAL.DBContext;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DAL.Repositories
{
    public class ViewRepository<T> : IViewRepository<T> where T : class
    {
        private readonly FoodContext _context;
        private readonly DbSet<T> _dbSet;

        private readonly bool _hasCurrentState;

        public ViewRepository(FoodContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();

            _hasCurrentState =
                typeof(T).GetProperty("CurrentState") != null;
        }

        // ===================== GET ALL =====================
        public async Task<List<T>> GetAllAsync()
        {
            IQueryable<T> query = _dbSet.AsNoTracking();

            if (_hasCurrentState)
            {
                query = query.Where(x =>
                    EF.Property<int>(x, "CurrentState") > 0);
            }

            return await query.ToListAsync();
        }

        // ===================== GET WITH FILTER =====================
        public async Task<List<T>> GetList(Expression<Func<T, bool>> filter)
        {
            IQueryable<T> query =
                _dbSet.AsNoTracking().Where(filter);

            if (_hasCurrentState)
            {
                query = query.Where(x =>
                    EF.Property<int>(x, "CurrentState") > 0);
            }

            return await query.ToListAsync();
        }

        // ===================== GET FIRST =====================
        public async Task<T?> GetFirstOrDefault(
            Expression<Func<T, bool>> filter)
        {
            IQueryable<T> query =
                _dbSet.AsNoTracking().Where(filter);

            if (_hasCurrentState)
            {
                query = query.Where(x =>
                    EF.Property<int>(x, "CurrentState") > 0);
            }

            return await query.FirstOrDefaultAsync();
        }

        // ===================== GET BY ID =====================
        public async Task<T?> GetByIdAsync(Guid id)
        {
            IQueryable<T> query = _dbSet.AsNoTracking();

            query = query.Where(x =>
                EF.Property<Guid>(x, "Id") == id);

            if (_hasCurrentState)
            {
                query = query.Where(x =>
                    EF.Property<int>(x, "CurrentState") > 0);
            }

            return await query.FirstOrDefaultAsync();
        }

        // ===================== NO INCLUDE SUPPORT =====================
        public Task<List<T>> GetAllWithIncludeAsync(
            params Expression<Func<T, object>>[] includes)
        {
            throw new NotSupportedException(
                "Views do not support Includes.");
        }
    }
}