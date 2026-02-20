using Company.Auth.Application.Interface.Services;
using Company.Auth.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
namespace Company.Auth.Infrastructure
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddInfrastructureInyectionServices(this IServiceCollection services, IConfiguration config, IHostEnvironment env, string webRootPath)
        {
            // services
            services.AddScoped<IUserContextService, UserContextService>();

            // Middlware

            services.AddHttpContextAccessor();


            services.AddScoped<ITokenService, JwtTokenService>();

            return services;
        }        
    }
}
