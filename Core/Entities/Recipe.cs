namespace Core.Entities;

public class Recipe : BaseEntity
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }

    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = [];
}
