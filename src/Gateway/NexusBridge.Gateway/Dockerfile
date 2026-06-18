# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

# Copy solution file
COPY NexusBridge.sln .

# Copy Gateway project
COPY src/Gateway/NexusBridge.Gateway/NexusBridge.Gateway.csproj src/Gateway/NexusBridge.Gateway/

# Restore dependencies
RUN dotnet restore src/Gateway/NexusBridge.Gateway/NexusBridge.Gateway.csproj

# Copy all source files
COPY . .

# Publish release
WORKDIR /source/src/Gateway/NexusBridge.Gateway
RUN dotnet publish -c Release -o /app

# Ensure appsettings.Development.json is excluded
RUN rm -f /app/appsettings.Development.json

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "NexusBridge.Gateway.dll"]
