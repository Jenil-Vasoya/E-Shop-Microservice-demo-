# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

# Copy solution file
COPY ShopEasy.sln .

# Copy Gateway project
COPY src/Gateway/ShopEasy.Gateway/ShopEasy.Gateway.csproj src/Gateway/ShopEasy.Gateway/

# Restore dependencies
RUN dotnet restore src/Gateway/ShopEasy.Gateway/ShopEasy.Gateway.csproj

# Copy all source files
COPY . .

# Publish release
WORKDIR /source/src/Gateway/ShopEasy.Gateway
RUN dotnet publish -c Release -o /app

# Ensure appsettings.Development.json is excluded
RUN rm -f /app/appsettings.Development.json

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "ShopEasy.Gateway.dll"]
