using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class SupplierIngredientConfiguration : IEntityTypeConfiguration<SupplierIngredient>
{
    public void Configure(EntityTypeBuilder<SupplierIngredient> builder)
    {
        builder.ToTable("supplieringredients");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");

        builder.Property(x => x.SupplierId).HasColumnName("supplier_id").IsRequired(false);

        builder.Property(x => x.IngredientId).HasColumnName("ingredient_id").IsRequired();

        builder.Property(x => x.Price).HasColumnName("price").HasPrecision(12, 2).IsRequired();

        builder
            .HasOne(x => x.Supplier)
            .WithMany(x => x.SupplierIngredients)
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.SetNull);

        builder
            .HasOne(x => x.Ingredient)
            .WithOne(x => x.SupplierIngredient)
            .HasForeignKey<SupplierIngredient>(x => x.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.IngredientId).IsUnique();

        builder.ToTable(t => t.HasCheckConstraint("chk_price", "price >= 0"));
    }
}
