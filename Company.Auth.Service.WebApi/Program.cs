using Asp.Versioning.ApiExplorer;
using Company.Auth.Application.UseCases;
using Company.Auth.Cross.Logging;
using Company.Auth.Infrastructure;
using Company.Auth.Persistence;
using Company.Auth.Service.WebApi.ModulesExtension.Authentication;
using Company.Auth.Service.WebApi.ModulesExtension.Authorization;
using Company.Auth.Service.WebApi.ModulesExtension.Cors;
using Company.Auth.Service.WebApi.ModulesExtension.Swagger;
using Company.Auth.Service.WebApi.ModulesExtension.Versioning;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddApplicationInyectionServices(builder.Configuration);
builder.Services.AddInfrastructureInyectionServices(builder.Configuration, builder.Environment, builder.Environment.WebRootPath);
builder.Services.AddPersistenceInyectionServices(builder.Configuration);


builder.Services.AddAuthenticationModule(builder.Configuration);
builder.Services.AddAuthorizationModule(builder.Configuration);
builder.Services.AddSwaggerModule(builder.Configuration);
builder.Services.AddVersioningModule(builder.Configuration);
builder.Services.AddCorsModule(builder.Configuration);


// Logger
//builder.Host.UseSerilog();
//builder.Services.AddCrossLoggerService(builder.Configuration);

// OpenTelemetry
//builder.Logging.AddAddCrossOpenTelemetryLog(builder.Configuration);
//builder.Services.AddCrossOpenTelemetryTraceMetric(builder.Configuration);


var app = builder.Build();

app.MapOpenApi();
var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    // build a swagger endpoint for each discovered API version
    foreach (var description in provider.ApiVersionDescriptions)
    {
        c.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json", description.GroupName.ToUpperInvariant());
    }
});


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Habilitar cors
app.UseCors("CorsPolicy");


// Validar si el token es Válido
app.UseAuthentication();

// una vez que se sepa la ruta, se va analizar si se tiene autorizacion a esa ruta
app.UseAuthorization();


app.MapControllers();

app.MapGet("/health", () => Results.Ok("Healthy"));

app.Run();
