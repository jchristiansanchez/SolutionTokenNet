using Company.Auth.Cross.Common;

namespace Company.Auth.Persistence.Repositories.Base
{
    public static class QueryableExtensions
    {
        public static IQueryable<T> Paginar<T>(this IQueryable<T> queryable, PageQueryableFilter paginacionQuery)
        {
            return queryable
                .Skip((paginacionQuery.Pagina - 1) * paginacionQuery.CantidadRegistrosPorPagina)
                .Take(paginacionQuery.CantidadRegistrosPorPagina);
        }
    }
}
