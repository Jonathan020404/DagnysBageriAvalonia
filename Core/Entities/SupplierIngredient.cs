namespace Core.Entities;

public class SupplierIngredient : BaseEntity
{
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;

    public decimal Price { get; set; }

    public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}
