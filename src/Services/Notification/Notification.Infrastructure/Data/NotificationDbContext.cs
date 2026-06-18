using Microsoft.EntityFrameworkCore;
using Notification.Domain.Entities;

namespace Notification.Infrastructure.Data
{
    /// <summary>
    /// Database context for the Notification Service.
    /// </summary>
    public class NotificationDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationDbContext"/> class.
        /// </summary>
        public NotificationDbContext(DbContextOptions<NotificationDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the notification logs.
        /// </summary>
        public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();

        /// <summary>
        /// Applies database configurations for the notification schema.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Set default schema
            modelBuilder.HasDefaultSchema("notification");

            // NotificationLog configuration
            modelBuilder.Entity<NotificationLog>(entity =>
            {
                entity.ToTable("notification_logs");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .HasDefaultValueSql("gen_random_uuid()");

                entity.Property(e => e.UserId)
                    .HasColumnName("user_id")
                    .IsRequired();

                entity.Property(e => e.Type)
                    .HasColumnName("type")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.Message)
                    .HasColumnName("message")
                    .IsRequired();

                entity.Property(e => e.Recipient)
                    .HasColumnName("recipient")
                    .HasMaxLength(250)
                    .IsRequired();

                entity.Property(e => e.SentAt)
                    .HasColumnName("sent_at")
                    .HasColumnType("timestamp with time zone")
                    .HasDefaultValueSql("now()")
                    .IsRequired();

                entity.HasIndex(e => e.UserId)
                    .HasDatabaseName("idx_notification_logs_user_id");
            });
        }
    }
}
