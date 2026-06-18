using Microsoft.EntityFrameworkCore;
using Cart.Domain.Entities;

namespace Cart.Infrastructure.Data
{
    /// <summary>
    /// Database context for the Cart Service.
    /// </summary>
    public class CartDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CartDbContext"/> class.
        /// </summary>
        public CartDbContext(DbContextOptions<CartDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the shopping carts.
        /// </summary>
        public DbSet<Domain.Entities.Cart> Carts => Set<Domain.Entities.Cart>();

        /// <summary>
        /// Gets or sets the cart items.
        /// </summary>
        public DbSet<CartItem> CartItems => Set<CartItem>();

        /// <summary>
        /// Applies database configurations for the cart schema.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Set default schema
            modelBuilder.HasDefaultSchema("cart");

            // Cart configuration
            modelBuilder.Entity<Domain.Entities.Cart>(entity =>
            {
                entity.ToTable("carts");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .HasDefaultValueSql("gen_random_uuid()");

                entity.Property(e => e.UserId)
                    .HasColumnName("user_id")
                    .IsRequired();

                entity.HasIndex(e => e.UserId)
                    .IsUnique()
                    .HasDatabaseName("idx_carts_user_id");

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
            });

            // CartItem configuration
            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.ToTable("cart_items");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .HasColumnName("id")
                    .HasDefaultValueSql("gen_random_uuid()");

                entity.Property(e => e.CartId)
                    .HasColumnName("cart_id")
                    .IsRequired();

                entity.Property(e => e.ProductId)
                    .HasColumnName("product_id")
                    .IsRequired();

                entity.Property(e => e.ProductName)
                    .HasColumnName("product_name")
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(e => e.UnitPrice)
                    .HasColumnName("unit_price")
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();

                entity.Property(e => e.Quantity)
                    .HasColumnName("quantity")
                    .IsRequired();

                entity.Property(e => e.ImageUrl)
                    .HasColumnName("image_url")
                    .HasMaxLength(1000)
                    .IsRequired(false);

                entity.Property(e => e.AddedAt)
                    .HasColumnName("added_at")
                    .HasColumnType("timestamp with time zone")
                    .HasDefaultValueSql("now()")
                    .IsRequired();

                // Unique constraint on cart_id and product_id together
                entity.HasIndex(e => new { e.CartId, e.ProductId })
                    .IsUnique()
                    .HasDatabaseName("uq_cart_product");

                entity.HasIndex(e => e.CartId)
                    .HasDatabaseName("idx_cart_items_cart_id");

                entity.HasOne(e => e.Cart)
                    .WithMany(c => c.Items)
                    .HasForeignKey(e => e.CartId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("fk_carts");
            });
        }
    }
}
