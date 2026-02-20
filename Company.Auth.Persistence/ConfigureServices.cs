using Company.Auth.Application.Interface.Persistence.Context;
using Company.Auth.Application.Interface.Persistence.Repositories;
using Company.Auth.Persistence.Dapper;
using Company.Auth.Persistence.EFCore;
using Company.Auth.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Company.Auth.Persistence
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddPersistenceInyectionServices(this IServiceCollection services, IConfiguration configuration)
        {
            // EF
            services.AddDbContext<EFCoreContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("NorthwindConnection")
            ,sqlOptions => sqlOptions.EnableRetryOnFailure()
            ));

            // Dapper
            services.AddScoped<IDbConnectionFactory, DbConnectionFactory>();

            services.AddScoped<IRolRepository, RolRepository>();
            services.AddScoped<IUserRepository, UserRepository>();


            return services;
        }
    }
}

