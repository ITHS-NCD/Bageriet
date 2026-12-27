using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class IngredientMapping
{
    public static IngredientListDto MapTo(this Ingredient ingredient)
    {
        return new IngredientListDto
        {
            Id = ingredient.Id,
            ItemNumber = ingredient.ItemNumber,
            IngredientName = ingredient.IngredientName,
            KgPrice = ingredient.KgPrice,
            Supplier = ingredient.Supplier is null ? "Saknas" : ingredient.Supplier.SupplierName
        };
    }
}
