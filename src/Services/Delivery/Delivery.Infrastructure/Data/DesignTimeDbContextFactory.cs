using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Delivery.Infrastructure.Data
{
    /// <summary>
    /// Design-time factory for creating <see cref="DeliveryDbContext"/>.
    /// </summary>
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<DeliveryDbContext>
    {
        /// <summary>
        /// Creates a new instance of <see cref="DeliveryDbContext"/> for migrations.
        /// </summary>
        public DeliveryDbContext CreateDbContext(string[] args)
        {
            var apiProjectPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "Delivery.API");
            if (!Directory.Exists(apiProjectPath))
            {
                apiProjectPath = Directory.GetCurrentDirectory();
            }

            var configuration = new ConfigurationBuilder()
                .SetBasePath(apiProjectPath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? "Host=localhost;Database=ecommerce;Username=nexus_user;Password=nexus_pass;SearchPath=delivery";

            var builder = new DbContextOptionsBuilder<DeliveryDbContext>();
            builder.UseNpgsql(connectionString, o => o.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: System.TimeSpan.FromSeconds(30), errorCodesToAdd: null));

            return new DeliveryDbContext(builder.Options);
        }
    }
}
