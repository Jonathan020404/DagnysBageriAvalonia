namespace Core.Entities;

public class StockWithdrawal : BaseEntity
{
    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;

    public decimal Quantity { get; set; }
    public DateTime WithdrawalDate { get; set; } = DateTime.UtcNow;
}
