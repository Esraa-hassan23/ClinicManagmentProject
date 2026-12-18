using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;
using ClinicManagment.Context;
using ClinicManagment.Entities;
using ClinicManagment.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagment.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly ClinicDbContext _DbContext;
        protected DbSet<TEntity> _set;
        public GenericRepository(ClinicDbContext dbContext )
        {
            _DbContext = dbContext;
            _set = _DbContext.Set<TEntity>();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
       => await _set.AsNoTracking().ToListAsync(ct);
        public async Task<TEntity?> GetDetailsByIdAsync(int id, CancellationToken ct = default)
       => await _set.FindAsync([id],ct);


        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _set.Add(entity);
            return await _DbContext.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _set.Remove(entity);
            return await _DbContext.SaveChangesAsync(ct);
        }

      
        public Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            _set.Update(entity);
            return _DbContext.SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default)
        => await _set.AnyAsync(expression, ct);
    }
}
