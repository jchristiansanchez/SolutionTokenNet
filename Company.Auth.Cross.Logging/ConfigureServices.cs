using Company.Auth.Cross.Logging.Logger;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace Company.Auth.Cross.Logging
{
    public static class ConfigureServices
    {

        public static IServiceCollection AddCrossLoggerService(this IServiceCollection services, IConfiguration configuration)
        {

            // Logger
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .Enrich.FromLogContext()
                //.Enrich.WithProperty("service.name", "CategoryApp")
                .Enrich.WithClientIp()
                .Enrich.WithEnvironmentName()
                .WriteTo.Console()
                /*
                 el id se genera automaticamente: la configuracion en el appsetting: CorrelationId: {CorrelationId}
                .Enrich.WithCorrelationId()
                 */
                //.WriteTo.OpenTelemetry(options =>
                //{
                //    options.Endpoint = "http://otel-collector:4317";
                //})

                .CreateLogger();

            services.AddSerilog();

            // Register custom logger
            services.AddScoped(typeof(IAppLogger<>), typeof(AppLogger<>));

            return services;
        }

        
        
    }
}
