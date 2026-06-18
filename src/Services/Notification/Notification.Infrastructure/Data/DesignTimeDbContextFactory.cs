using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Notification.Infrastructure.Data
{
    /// <summary>
    /// Design-time factory for creating <see cref="NotificationDbContext"/>.
    /// </summary>
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<NotificationDbContext>
    {
        /// <summary>
        /// Creates a new instance of <see cref="NotificationDbContext"/> for migrations.
        /// </summary>
        public NotificationDbContext CreateDbContext(string[] args)
        {
            var apiProjectPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "Notification.API");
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
                ?? "Host=localhost;Database=ecommerce;Username=nexus_user;Password=nexus_pass;SearchPath=notification";

            var builder = new DbContextOptionsBuilder<NotificationDbContext>();
            builder.UseNpgsql(connectionString, o => o.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: System.TimeSpan.FromSeconds(30), errorCodesToAdd: null));

            return new NotificationDbContext(builder.Options);
        }
    }
}
