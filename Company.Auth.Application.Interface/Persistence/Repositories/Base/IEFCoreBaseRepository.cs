using Company.Auth.Cross.Common;
using Company.Auth.Domain.Common;
using System.Linq.Expressions;

namespace Company.Auth.Application.Interface.Persistence.Repositories.Base
{
    public interface IEFCoreBaseRepository<TEntity, TEntityPage> where TEntity : BaseEntity, new() where TEntityPage : PageQueryableFilter
    {
        Task<IReadOnlyList<TEntity>> GetAllEntityAsync(CancellationToken cancellationToken = default);
        Task<ResponsePageT<TEntity>> GetAllEntityByPageAsync(TEntityPage entityPage, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<TEntity>> GetAllEntityFilterAsync(Expression<Func<TEntity, bool>> predicate,
                                       Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
                                       List<Expression<Func<TEntity, object>>>? includes = null,
                                       bool disableTracking = true, CancellationToken cancellationToken = default);
        Task<TEntity> GetEntityByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<TEntity> AddEntityAsync(TEntity entity, CancellationToken cancellationToken = default);
        Task<TEntity> UpdateEntityAsync(TEntity entity, CancellationToken cancellationToken = default);
        Task DeleteEntityAsync(TEntity entity, CancellationToken cancellationToken = default);
        Task<int> AddEntityAndReturnAffectedCountAsync(TEntity entity, CancellationToken cancellationToken = default);

        void AddEntityVoid(TEntity entity);
        void UpdateEntityVoid(TEntity entity);
        void DeleteEntityVoid(TEntity entity);
    }
}
