using Microsoft.EntityFrameworkCore;

namespace Delivery.Infrastructure.Data
{
    /// <summary>
    /// Database context for the Delivery Service.
    /// </summary>
    public class DeliveryDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeliveryDbContext"/> class.
        /// </summary>
        public DeliveryDbContext(DbContextOptions<DeliveryDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the deliveries.
        /// </summary>
        public DbSet<Domain.Entities.Delivery> Deliveries => Set<Domain.Entities.Delivery>();

        /// <summary>
        /// Applies database configurations for the delivery schema.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Set default schema
            modelBuilder.HasDefaultSchema("delivery");

            // Delivery configuration
            modelBuilder.Entity<Domain.Entities.Delivery>(entity =>
            {
                entity.ToTable("deliveries");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .HasDefaultValueSql("gen_random_uuid()");

                entity.Property(e => e.OrderId)
                    .HasColumnName("order_id")
                    .IsRequired();

                entity.Property(e => e.RecipientName)
                    .HasColumnName("recipient_name")
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(e => e.ShippingAddress)
                    .HasColumnName("shipping_address")
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(e => e.Status)
                    .HasColumnName("status")
                    .HasConversion<int>()
                    .IsRequired();

                entity.Property(e => e.EstimatedDeliveryTime)
                    .HasColumnName("estimated_delivery_time")
                    .HasColumnType("timestamp with time zone")
                    .IsRequired();

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at")
                    .HasColumnType("timestamp with time zone")
                    .HasDefaultValueSql("now()")
                    .IsRequired();

                entity.Property(e => e.UpdatedAt)
                    .HasColumnName("updated_at")
                    .HasColumnType("timestamp with time zone")
                    .HasDefaultValueSql("now()")
                    .IsRequired();

                entity.HasIndex(e => e.OrderId)
                    .IsUnique()
                    .HasDatabaseName("idx_deliveries_order_id");
            });
        }
    }
}
