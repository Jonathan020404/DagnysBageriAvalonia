namespace Core.Entities;

public class Purchase : BaseEntity
{
    public int SupplierIngredientId { get; set; }
    public SupplierIngredient SupplierIngredient { get; set; } = null!;

    public decimal Quantity { get; set; }
    public decimal Price { get; set; }

    public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
}
