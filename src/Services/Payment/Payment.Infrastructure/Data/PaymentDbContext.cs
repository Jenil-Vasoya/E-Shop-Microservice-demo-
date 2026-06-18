using Microsoft.EntityFrameworkCore;

namespace Payment.Infrastructure.Data
{
    /// <summary>
    /// Database context for the Payment Service.
    /// </summary>
    public class PaymentDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PaymentDbContext"/> class.
        /// </summary>
        public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the payments.
        /// </summary>
        public DbSet<Domain.Entities.Payment> Payments => Set<Domain.Entities.Payment>();

        /// <summary>
        /// Applies database configurations for the payment schema.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Set default schema
            modelBuilder.HasDefaultSchema("payment");

            // Payment configuration
            modelBuilder.Entity<Domain.Entities.Payment>(entity =>
            {
                entity.ToTable("payments");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .HasDefaultValueSql("gen_random_uuid()");

                entity.Property(e => e.OrderId)
                    .HasColumnName("order_id")
                    .IsRequired();

                entity.Property(e => e.Amount)
                    .HasColumnName("amount")
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();

                entity.Property(e => e.Status)
                    .HasColumnName("status")
                    .HasConversion<int>()
                    .IsRequired();

                entity.Property(e => e.PaymentMethod)
                    .HasColumnName("payment_method")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.TransactionId)
                    .HasColumnName("transaction_id")
                    .HasMaxLength(100)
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
                    .HasDatabaseName("idx_payments_order_id");

                entity.HasIndex(e => e.TransactionId)
                    .IsUnique()
                    .HasDatabaseName("idx_payments_transaction_id");
            });
        }
    }
}
