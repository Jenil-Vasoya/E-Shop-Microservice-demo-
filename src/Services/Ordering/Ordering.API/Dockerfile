# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

# Copy solution file
COPY NexusBridge.sln .

# Copy Ordering service layers
COPY src/Services/Ordering/Ordering.Domain/Ordering.Domain.csproj src/Services/Ordering/Ordering.Domain/
COPY src/Services/Ordering/Ordering.Application/Ordering.Application.csproj src/Services/Ordering/Ordering.Application/
COPY src/Services/Ordering/Ordering.Infrastructure/Ordering.Infrastructure.csproj src/Services/Ordering/Ordering.Infrastructure/
COPY src/Services/Ordering/Ordering.API/Ordering.API.csproj src/Services/Ordering/Ordering.API/

# Restore dependencies
RUN dotnet restore src/Services/Ordering/Ordering.API/Ordering.API.csproj

# Copy all source files
COPY . .

# Publish release
WORKDIR /source/src/Services/Ordering/Ordering.API
RUN dotnet publish -c Release -o /app

# Ensure appsettings.Development.json is excluded
RUN rm -f /app/appsettings.Development.json

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "Ordering.API.dll"]
