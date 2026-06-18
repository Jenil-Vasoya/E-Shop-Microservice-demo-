using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Cart.Infrastructure.Data
{
    /// <summary>
    /// Design-time factory for creating <see cref="CartDbContext"/>.
    /// </summary>
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<CartDbContext>
    {
        /// <summary>
        /// Creates a new instance of <see cref="CartDbContext"/> for migrations.
        /// </summary>
        public CartDbContext CreateDbContext(string[] args)
        {
            var apiProjectPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "Cart.API");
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
                ?? "Host=localhost;Database=ecommerce;Username=nexus_user;Password=nexus_pass;SearchPath=cart";

            var builder = new DbContextOptionsBuilder<CartDbContext>();
            builder.UseNpgsql(connectionString, o => o.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: System.TimeSpan.FromSeconds(30), errorCodesToAdd: null));

            return new CartDbContext(builder.Options);
        }
    }
}
