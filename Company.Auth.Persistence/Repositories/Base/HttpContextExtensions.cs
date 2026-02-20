using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Company.Auth.Persistence.Repositories.Base
{
    public static class HttpContextExtensions
    {
        public async static Task InsertarParametrosPaginacion<T>(this HttpContext httpContext,
           IQueryable<T> queryable, int cantidadRegistrosPorPagina)
        {
            double cantidad = await queryable.CountAsync();
            double cantidadPaginas = Math.Ceiling(cantidad / cantidadRegistrosPorPagina);
            httpContext.Response.Headers.Add("X-Total-Pages", cantidadPaginas.ToString());
        }
    }
}
