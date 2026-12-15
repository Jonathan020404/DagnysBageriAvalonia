using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.ToTable("recipes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).HasColumnName("id");

        builder.Property(x => x.ProductId).HasColumnName("product_id").IsRequired();

        builder.Property(x => x.Quantity).HasColumnName("quantity").IsRequired();

        builder
            .HasOne(x => x.Product)
            .WithOne(x => x.Recipe)
            .HasForeignKey<Recipe>(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.ProductId).IsUnique();

        builder.ToTable(t => t.HasCheckConstraint("chk_quantity", "quantity > 0"));
    }
}
