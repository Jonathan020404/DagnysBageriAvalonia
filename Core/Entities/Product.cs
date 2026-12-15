namespace Core.Entities;

public class Product : BaseEntity
{
    public string ProductName { get; set; } = string.Empty;

    public Recipe? Recipe { get; set; }
}
