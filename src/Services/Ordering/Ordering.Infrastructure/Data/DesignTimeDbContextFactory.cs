using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Ordering.Infrastructure.Data
{
    /// <summary>
    /// Design-time factory for creating <see cref="OrderingDbContext"/>.
    /// </summary>
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<OrderingDbContext>
    {
        /// <summary>
        /// Creates a new instance of <see cref="OrderingDbContext"/> for migrations.
        /// </summary>
        public OrderingDbContext CreateDbContext(string[] args)
        {
            var apiProjectPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "Ordering.API");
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
                ?? "Host=localhost;Database=ecommerce;Username=nexus_user;Password=nexus_pass;SearchPath=ordering";

            var builder = new DbContextOptionsBuilder<OrderingDbContext>();
            builder.UseNpgsql(connectionString, o => o.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: System.TimeSpan.FromSeconds(30), errorCodesToAdd: null));

            return new OrderingDbContext(builder.Options);
        }
    }
}
