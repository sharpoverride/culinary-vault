# Multi-stage Dockerfile for Culinary Vault (Cămara Culinară)
# .NET 10 Blazor hybrid application

# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution and project files first for better caching
COPY CulinaryVault.sln .
COPY CulinaryVault.Server/CulinaryVault.Server.csproj CulinaryVault.Server/
COPY CulinaryVault.Client/CulinaryVault.Client.csproj CulinaryVault.Client/
COPY CulinaryVault.Shared/CulinaryVault.Shared.csproj CulinaryVault.Shared/
COPY CulinaryVault.Tests/CulinaryVault.Tests.csproj CulinaryVault.Tests/
COPY CulinaryVault.E2E/CulinaryVault.E2E.csproj CulinaryVault.E2E/

# Restore dependencies
RUN dotnet restore CulinaryVault.sln

# Copy all source code
COPY . .

# Build and publish the Server project (which includes Client and Shared)
WORKDIR /src/CulinaryVault.Server
RUN dotnet publish -c Release -o /app/publish --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Create directories for persistent data and uploads
RUN mkdir -p /app/data && \
    mkdir -p /app/wwwroot/uploads && \
    chmod 777 /app/data && \
    chmod 777 /app/wwwroot/uploads

# Copy published application
COPY --from=build /app/publish .

# Expose port 8080 (default for ASP.NET Core in containers)
EXPOSE 8080

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "CulinaryVault.Server.dll"]
