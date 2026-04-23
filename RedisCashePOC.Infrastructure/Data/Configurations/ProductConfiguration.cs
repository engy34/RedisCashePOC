using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RedisCashePOC.Domain.Entities;

namespace RedisCashePOC.Infrastructure.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Id)
                .ValueGeneratedNever();

            builder.Property(p => p.Name).IsRequired().HasMaxLength(200);

            builder.Property(p => p.Price).HasPrecision(18, 2).IsRequired();

            // ── Numeric with sensible constraint ──────────────────────────
            builder.Property(p => p.Stock).IsRequired();

            // ── Audit timestamps ──────────────────────────────────────────
            builder.Property(p => p.CreatedAt)
                .IsRequired();

            builder.Property(p => p.UpdatedAt)
                .IsRequired(false); // nullable — null means never updated

            // ── Table name explicit (don't rely on DbSet name convention) ──
            builder.ToTable("Products");
        }
    }
}
