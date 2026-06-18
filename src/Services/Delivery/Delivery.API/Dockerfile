# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

# Copy solution file
COPY NexusBridge.sln .

# Copy Delivery service layers
COPY src/Services/Delivery/Delivery.Domain/Delivery.Domain.csproj src/Services/Delivery/Delivery.Domain/
COPY src/Services/Delivery/Delivery.Application/Delivery.Application.csproj src/Services/Delivery/Delivery.Application/
COPY src/Services/Delivery/Delivery.Infrastructure/Delivery.Infrastructure.csproj src/Services/Delivery/Delivery.Infrastructure/
COPY src/Services/Delivery/Delivery.API/Delivery.API.csproj src/Services/Delivery/Delivery.API/

# Restore dependencies
RUN dotnet restore src/Services/Delivery/Delivery.API/Delivery.API.csproj

# Copy all source files
COPY . .

# Publish release
WORKDIR /source/src/Services/Delivery/Delivery.API
RUN dotnet publish -c Release -o /app

# Ensure appsettings.Development.json is excluded
RUN rm -f /app/appsettings.Development.json

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "Delivery.API.dll"]
