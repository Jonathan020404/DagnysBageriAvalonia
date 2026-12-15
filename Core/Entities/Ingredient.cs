namespace Core.Entities;

public class Ingredient : BaseEntity
{
    public string ItemNumber { get; set; } = string.Empty;
    public string IngredientName { get; set; } = string.Empty;
    public decimal MinStock { get; set; }

    public SupplierIngredient? SupplierIngredient { get; set; }

    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = [];

    public ICollection<StockWithdrawal> StockWithdrawals { get; set; } = [];
}
