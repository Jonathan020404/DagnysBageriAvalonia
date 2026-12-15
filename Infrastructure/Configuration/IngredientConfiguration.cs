using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.ToTable("ingredients");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");

        builder
            .Property(x => x.ItemNumber)
            .HasColumnName("itemnumber")
            .HasMaxLength(15)
            .IsRequired();

        builder.HasIndex(x => x.ItemNumber).IsUnique();

        builder
            .Property(x => x.IngredientName)
            .HasColumnName("ingredientname")
            .HasMaxLength(50)
            .IsRequired();

        builder
            .Property(x => x.MinStock)
            .HasColumnName("minstock")
            .HasPrecision(12, 2)
            .HasDefaultValue(0m)
            .IsRequired();

        builder.ToTable(t => t.HasCheckConstraint("chk_minstock", "minstock >= 0"));
    }
}
