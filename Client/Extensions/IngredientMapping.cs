using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class IngredientMapping
{
    public static IngredientListDTO MapTo(this Ingredient ingredient)
    {
        return new IngredientListDTO
        {
            Id = ingredient.Id,
            ItemNumber = ingredient.ItemNumber,
            IngredientName = ingredient.IngredientName,
            MinStock = ingredient.MinStock,
            Price = ingredient.SupplierIngredient?.Price ?? 0,
            SupplierName = ingredient.SupplierIngredient?.Supplier?.SupplierName,
        };
    }
}
