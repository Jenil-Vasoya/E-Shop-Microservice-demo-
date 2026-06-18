# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

# Copy solution file
COPY NexusBridge.sln .

# Copy Product service layers
COPY src/Services/Product/Product.Domain/Product.Domain.csproj src/Services/Product/Product.Domain/
COPY src/Services/Product/Product.Application/Product.Application.csproj src/Services/Product/Product.Application/
COPY src/Services/Product/Product.Infrastructure/Product.Infrastructure.csproj src/Services/Product/Product.Infrastructure/
COPY src/Services/Product/Product.API/Product.API.csproj src/Services/Product/Product.API/

# Restore dependencies
RUN dotnet restore src/Services/Product/Product.API/Product.API.csproj

# Copy all source files
COPY . .

# Publish release
WORKDIR /source/src/Services/Product/Product.API
RUN dotnet publish -c Release -o /app

# Ensure appsettings.Development.json is excluded
RUN rm -f /app/appsettings.Development.json

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "Product.API.dll"]
