namespace Client.DTOs;

public class IngredientListDTO
{
    public int Id { get; set; }
    public required string ItemNumber { get; set; }
    public required string IngredientName { get; set; }
    public decimal MinStock { get; set; }
    public decimal Price { get; set; }
    public string? SupplierName { get; set; }
}
