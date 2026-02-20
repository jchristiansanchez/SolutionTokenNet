namespace Company.Auth.Service.WebApi.ModulesExtension.Authorization
{
    public static class AuthorizationExtensions
    {
        public static IServiceCollection AddAuthorizationModule(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthorization(opciones =>
            {
                opciones.AddPolicy("Policy-Admin", politica => politica.RequireRole("Admin"));                
            });

            return services;
        }
    }
}

