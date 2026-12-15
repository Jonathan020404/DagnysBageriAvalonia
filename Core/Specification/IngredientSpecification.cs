using Core.Entities;

namespace Core.Specification;

public class IngredientSpecification : BaseSpecification<Ingredient>
{
    public IngredientSpecification(string? searchValue, string? sort)
        : base(x =>
            string.IsNullOrWhiteSpace(searchValue)
            || x.IngredientName.ToLower().Contains(searchValue.ToLower())
        )
    {
        switch (sort)
        {
            case "nameDesc":
                AddOrderByDescending(x => x.IngredientName);
                break;

            default:
                AddOrderByAscending(x => x.IngredientName);
                break;
        }

        AddInclude("SupplierIngredient.Supplier");
    }
}
