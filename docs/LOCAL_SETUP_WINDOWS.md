# Running NexusBridge Services Locally on Windows (Without Docker)

This guide walks you through setting up and running the NexusBridge microservices on your local machine using standard Windows processes.

---

## 1. Prerequisites

Before running the microservices, make sure you have the following installed and running on your local machine:

1. **.NET 8 SDK**
   * Download and install the latest .NET 8 SDK from [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/8.0).
   * Verify by running `dotnet --version` in your terminal.

2. **PostgreSQL 16**
   * Ensure PostgreSQL is installed and running on port `5432`.
   * Log in to PostgreSQL (using pgAdmin or `psql`) and run the setup script `db/init.sql` to initialize the database `ecommerce`, user `nexus_user`, password `nexus_pass`, and schemas.
   * If you already have PostgreSQL installed, ensure the connection details in `appsettings.json` match your local setup:
     ```json
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=ecommerce;Username=nexus_user;Password=nexus_pass;SearchPath=<schema_name>"
     }
     ```

3. **RabbitMQ**
   * Ensure RabbitMQ is running locally on port `5672` (AMQP protocol) and `15672` (Management UI).
   * If running RabbitMQ locally without Docker, make sure the service is started in Windows Services.
   * Verify connection URL in `appsettings.json`:
     ```json
     "RabbitMQ": {
       "Uri": "amqp://guest:guest@localhost:5672"
     }
     ```

---

## 2. Launching Services Manually

To start the implemented services, open a new PowerShell or command prompt window for each service and run the following command from the root folder `d:\E-com`:

### Identity Service (Port 5001)
```powershell
dotnet run --project src/Services/Identity/Identity.API/Identity.API.csproj
```

### Product Service (Port 5002)
```powershell
dotnet run --project src/Services/Product/Product.API/Product.API.csproj
```

### Cart Service (Port 5003)
```powershell
dotnet run --project src/Services/Cart/Cart.API/Cart.API.csproj
```

---

## 3. Swagger UI URLs

Once started, each service launches its own Swagger documentation page at the following locations:
* **Identity API**: [http://localhost:5001/swagger](http://localhost:5001/swagger)
* **Product API**: [http://localhost:5002/swagger](http://localhost:5002/swagger)
* **Cart API**: [http://localhost:5003/swagger](http://localhost:5003/swagger)

---

## 4. Automation script (`run_local.ps1`)

To make starting these services easier, a script called `run_local.ps1` has been created at the project root. To start all currently implemented services:
1. Open PowerShell.
2. Navigate to the root directory `d:\E-com`.
3. Run `.\run_local.ps1`.
