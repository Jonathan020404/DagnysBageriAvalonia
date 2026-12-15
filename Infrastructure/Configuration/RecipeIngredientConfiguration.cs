using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class RecipeIngredientConfiguration : IEntityTypeConfiguration<RecipeIngredient>
{
    public void Configure(EntityTypeBuilder<RecipeIngredient> builder)
    {
        builder.ToTable("recipeingredients");

        builder.HasKey(x => new { x.RecipeId, x.IngredientId });

        builder.Property(x => x.RecipeId).HasColumnName("recipe_id");

        builder.Property(x => x.IngredientId).HasColumnName("ingredient_id");

        builder
            .Property(x => x.Quantity)
            .HasColumnName("quantity")
            .HasPrecision(12, 2)
            .IsRequired();

        builder
            .HasOne(x => x.Recipe)
            .WithMany(x => x.RecipeIngredients)
            .HasForeignKey(x => x.RecipeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(x => x.Ingredient)
            .WithMany(x => x.RecipeIngredients)
            .HasForeignKey(x => x.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(t => t.HasCheckConstraint("chk_quantity", "quantity > 0"));
    }
}
