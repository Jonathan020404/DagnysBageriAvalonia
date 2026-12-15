using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
{
    public void Configure(EntityTypeBuilder<Purchase> builder)
    {
        builder.ToTable("purchases");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");

        builder
            .Property(x => x.SupplierIngredientId)
            .HasColumnName("supplieringredient_id")
            .IsRequired();

        builder
            .Property(x => x.Quantity)
            .HasColumnName("quantity")
            .HasPrecision(12, 2)
            .IsRequired();

        builder.Property(x => x.Price).HasColumnName("price").HasPrecision(12, 2).IsRequired();

        builder
            .Property(x => x.PurchaseDate)
            .HasColumnName("purchasedate")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder
            .HasOne(x => x.SupplierIngredient)
            .WithMany(x => x.Purchases)
            .HasForeignKey(x => x.SupplierIngredientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("chk_quantity", "quantity > 0");
            t.HasCheckConstraint("chk_price", "price >= 0");
        });
    }
}
