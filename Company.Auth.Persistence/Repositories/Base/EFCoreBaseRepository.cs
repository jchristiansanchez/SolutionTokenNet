using Company.Auth.Application.Interface.Persistence.Repositories.Base;
using Company.Auth.Cross.Common;
using Company.Auth.Domain.Common;
using Company.Auth.Persistence.EFCore;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Company.Auth.Persistence.Repositories.Base
{
    public class EFCoreBaseRepository<TEntity, TEntityPage> : IEFCoreBaseRepository<TEntity, TEntityPage> where TEntity : BaseEntity, new() where TEntityPage : PageQueryableFilter
    {
        protected readonly EFCoreContext _context;
        public EFCoreBaseRepository(EFCoreContext context)
        {
            _context = context;
        }

        public async Task<TEntity> AddEntityAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            _context.Set<TEntity>().Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return entity;
        }

        public async Task DeleteEntityAsync(TEntity entity, CancellationToken cancellationToken)
        {
            _context.Set<TEntity>().Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<int> AddEntityAndReturnAffectedCountAsync(TEntity entity, CancellationToken cancellationToken)
        {
            _context.Set<TEntity>().Add(entity);
            var result = await _context.SaveChangesAsync(cancellationToken);
            return result;
        }

        public async Task<ResponsePageT<TEntity>> GetAllEntityByPageAsync(TEntityPage entity, CancellationToken cancellationToken)
        {
            var queryable = _context.Set<TEntity>().AsQueryable();

            var totalCount = await queryable.CountAsync(cancellationToken);
            var items = await queryable
                .Paginar(entity)
                .ToListAsync(cancellationToken);

            return new ResponsePageT<TEntity>
            {
                Items = items,
                TotalCount = totalCount
            };
        }

        public async Task<IReadOnlyList<TEntity>> GetAllEntityAsync(CancellationToken cancellationToken)
        {
            return await _context.Set<TEntity>().ToListAsync(cancellationToken);
        }
        public async Task<IReadOnlyList<TEntity>> GetAllEntityFilterAsync(Expression<Func<TEntity, bool>> predicate, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null, List<Expression<Func<TEntity, object>>>? includes = null, bool disableTracking = true, CancellationToken cancellationToken = default)
        {
            IQueryable<TEntity> query = _context.Set<TEntity>();

            if (disableTracking) query = query.AsNoTracking();

            if (includes != null) query = includes.Aggregate(query, (current, include) => current.Include(include));

            if (predicate != null) query = query.Where(predicate);

            if (orderBy != null)
                return await orderBy(query).ToListAsync(cancellationToken);

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<TEntity> GetEntityByIdAsync(int id, CancellationToken cancellationToken)
        {
            var entity = await _context.Set<TEntity>().FindAsync(id, cancellationToken);

            return entity;
        }
        public async Task<TEntity> UpdateEntityAsync(TEntity entity, CancellationToken cancellationToken)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync(cancellationToken);
            return entity;
        }

        #region NoAsync
        public void DeleteEntityVoid(TEntity entity)
        {
            _context.Set<TEntity>().Remove(entity);
        }
        public void AddEntityVoid(TEntity entity)
        {
            _context.Set<TEntity>().Add(entity);
        }
        public void UpdateEntityVoid(TEntity entity)
        {
            _context.Set<TEntity>().Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }
        #endregion

    }
}
