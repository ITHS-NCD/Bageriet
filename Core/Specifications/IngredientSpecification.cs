using System.Reflection.Metadata.Ecma335;
using Core.Entities;

namespace Core.Specifications;

public class IngredientSpecification : BaseSpecification<Ingredient>
{
    public IngredientSpecification(string? searchValue, string? sort) : base(x =>
        string.IsNullOrWhiteSpace(searchValue) || x.IngredientName.ToLower().Contains(searchValue.ToLower()))
    {
        switch (sort)
        {
            case "price":
                AddOrderByAscending(x => x.KgPrice);
                break;

            default:
                AddOrderByAscending(x => x.IngredientName);
                break;
        }

        AddInclude(x => x.Supplier!.ContactPerson);
        AddInclude(x => x.Supplier!.Address.PostalCode.City);
        // AddInclude("Supplier,ContactPerson");
        // AddInclude("Supplier.Address.PostalCode.City");
    }
}
