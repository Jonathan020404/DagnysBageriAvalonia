namespace Client.DTOs;

public class IngredientDTO
{
    public int Id { get; set; }
    public string ItemNumber { get; set; } = string.Empty;
    public string IngredientName { get; set; } = string.Empty;
    public decimal MinStock { get; set; }
    public decimal Price { get; set; }
    public int? SupplierId { get; set; }
}
