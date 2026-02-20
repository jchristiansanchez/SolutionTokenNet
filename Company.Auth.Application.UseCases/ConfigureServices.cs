using Company.Auth.Application.UseCases.Mappings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Company.Auth.Application.UseCases
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddApplicationInyectionServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(cfg => { }, typeof(MappingsProfile));

            services.AddScoped<IAccountApplication, AccountApplication>();
            services.AddTransient<IHashService, HashService>();

            return services;
        }
    }
}
