using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Payment.Infrastructure.Data
{
    /// <summary>
    /// Design-time factory for creating <see cref="PaymentDbContext"/>.
    /// </summary>
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<PaymentDbContext>
    {
        /// <summary>
        /// Creates a new instance of <see cref="PaymentDbContext"/> for migrations.
        /// </summary>
        public PaymentDbContext CreateDbContext(string[] args)
        {
            var apiProjectPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "Payment.API");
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
                ?? "Host=localhost;Database=ecommerce;Username=nexus_user;Password=nexus_pass;SearchPath=payment";

            var builder = new DbContextOptionsBuilder<PaymentDbContext>();
            builder.UseNpgsql(connectionString, o => o.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: System.TimeSpan.FromSeconds(30), errorCodesToAdd: null));

            return new PaymentDbContext(builder.Options);
        }
    }
}
