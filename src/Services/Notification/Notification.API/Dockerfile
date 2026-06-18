# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

# Copy solution file
COPY NexusBridge.sln .

# Copy Notification service layers
COPY src/Services/Notification/Notification.Domain/Notification.Domain.csproj src/Services/Notification/Notification.Domain/
COPY src/Services/Notification/Notification.Application/Notification.Application.csproj src/Services/Notification/Notification.Application/
COPY src/Services/Notification/Notification.Infrastructure/Notification.Infrastructure.csproj src/Services/Notification/Notification.Infrastructure/
COPY src/Services/Notification/Notification.API/Notification.API.csproj src/Services/Notification/Notification.API/

# Restore dependencies
RUN dotnet restore src/Services/Notification/Notification.API/Notification.API.csproj

# Copy all source files
COPY . .

# Publish release
WORKDIR /source/src/Services/Notification/Notification.API
RUN dotnet publish -c Release -o /app

# Ensure appsettings.Development.json is excluded
RUN rm -f /app/appsettings.Development.json

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "Notification.API.dll"]
