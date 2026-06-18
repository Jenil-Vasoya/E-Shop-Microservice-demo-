using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Identity.Infrastructure.Data
{
    /// <summary>
    /// Design-time factory for creating <see cref="IdentityDbContext"/>.
    /// </summary>
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<IdentityDbContext>
    {
        /// <summary>
        /// Creates a new instance of <see cref="IdentityDbContext"/> for design-time operations.
        /// </summary>
        public IdentityDbContext CreateDbContext(string[] args)
        {
            // First try to look in the API project directory if running migrations
            var apiProjectPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "Identity.API");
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
                ?? "Host=localhost;Database=ecommerce;Username=nexus_user;Password=nexus_pass;SearchPath=identity";

            var builder = new DbContextOptionsBuilder<IdentityDbContext>();
            builder.UseNpgsql(connectionString, o => o.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: System.TimeSpan.FromSeconds(30), errorCodesToAdd: null));

            return new IdentityDbContext(builder.Options);
        }
    }
}
