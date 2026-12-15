using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class StockWithdrawalConfiguration : IEntityTypeConfiguration<StockWithdrawal>
{
    public void Configure(EntityTypeBuilder<StockWithdrawal> builder)
    {
        builder.ToTable("stockwithdrawals");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");

        builder.Property(x => x.IngredientId).HasColumnName("ingredient_id").IsRequired();

        builder
            .Property(x => x.Quantity)
            .HasColumnName("quantity")
            .HasPrecision(12, 2)
            .IsRequired();

        builder
            .Property(x => x.WithdrawalDate)
            .HasColumnName("withdrawaldate")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder
            .HasOne(x => x.Ingredient)
            .WithMany(x => x.StockWithdrawals)
            .HasForeignKey(x => x.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(t => t.HasCheckConstraint("chk_quantity", "quantity > 0"));
    }
}
