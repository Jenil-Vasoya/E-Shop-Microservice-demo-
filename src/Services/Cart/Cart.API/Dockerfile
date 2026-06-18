# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

# Copy solution file
COPY NexusBridge.sln .

# Copy Cart service layers
COPY src/Services/Cart/Cart.Domain/Cart.Domain.csproj src/Services/Cart/Cart.Domain/
COPY src/Services/Cart/Cart.Application/Cart.Application.csproj src/Services/Cart/Cart.Application/
COPY src/Services/Cart/Cart.Infrastructure/Cart.Infrastructure.csproj src/Services/Cart/Cart.Infrastructure/
COPY src/Services/Cart/Cart.API/Cart.API.csproj src/Services/Cart/Cart.API/

# Restore dependencies
RUN dotnet restore src/Services/Cart/Cart.API/Cart.API.csproj

# Copy all source files
COPY . .

# Publish release
WORKDIR /source/src/Services/Cart/Cart.API
RUN dotnet publish -c Release -o /app

# Ensure appsettings.Development.json is excluded
RUN rm -f /app/appsettings.Development.json

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "Cart.API.dll"]
