using System.Linq.Expressions;
using ClinicManagment.Entities;

namespace ClinicManagment.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default!);

        Task<TEntity?> GetDetailsByIdAsync(int id, CancellationToken ct = default!);

        Task<int> AddAsync(TEntity entity, CancellationToken ct = default!);
        Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default!);
        Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default!);

        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken ct = default!);

    }
}
