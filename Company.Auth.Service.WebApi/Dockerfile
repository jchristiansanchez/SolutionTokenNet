# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
#EXPOSE 8080
EXPOSE 5159
USER root
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl ca-certificates \
    && rm -rf /var/lib/apt/lists/*

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Company.Auth.Service.WebApi/Company.Auth.Service.WebApi.csproj", "Company.Auth.Service.WebApi/"]
COPY ["Company.Auth.Application.UseCases/Company.Auth.Application.UseCases.csproj", "Company.Auth.Application.UseCases/"]
COPY ["Company.Auth.Application.Interface/Company.Auth.Application.Interface.csproj", "Company.Auth.Application.Interface/"]
COPY ["Company.Auth.Application.Common/Company.Auth.Application.Common.csproj", "Company.Auth.Application.Common/"]
COPY ["Company.Auth.Cross.Common/Company.Auth.Cross.Common.csproj", "Company.Auth.Cross.Common/"]
COPY ["Company.Auth.Domain/Company.Auth.Domain.csproj", "Company.Auth.Domain/"]
COPY ["Company.Auth.Cross.Logging/Company.Auth.Cross.Logging.csproj", "Company.Auth.Cross.Logging/"]
COPY ["Company.Auth.Infrastructure/Company.Auth.Infrastructure.csproj", "Company.Auth.Infrastructure/"]
COPY ["Company.Auth.Persistence/Company.Auth.Persistence.csproj", "Company.Auth.Persistence/"]
RUN dotnet restore "./Company.Auth.Service.WebApi/Company.Auth.Service.WebApi.csproj"
COPY . .
WORKDIR "/src/Company.Auth.Service.WebApi"
RUN dotnet build "./Company.Auth.Service.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Company.Auth.Service.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app

COPY --from=publish /app/publish .

# Kestrel escucha en todas las interfaces del contenedor
ENV ASPNETCORE_URLS=http://+:5159

ENTRYPOINT ["dotnet", "Company.Auth.Service.WebApi.dll"]