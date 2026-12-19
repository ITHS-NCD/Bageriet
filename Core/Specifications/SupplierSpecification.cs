using Core.Entities;

namespace Core.Specifications;

public class SupplierSpecification : BaseSpecification<Supplier>
{
    public SupplierSpecification(string? searchValue, string? sort) : base(x =>
        string.IsNullOrWhiteSpace(searchValue) || x.SupplierName.ToLower().Contains(searchValue.ToLower()))
    {
        switch (sort)
        {
            case "name":
                AddOrderByAscending(x => x.SupplierName);
                break;

            default:
                AddOrderByAscending(x => x.SupplierName);
                break;
        }

        AddInclude("Address.PostalCode.City");
        AddInclude(x => x.ContactPerson);
    }

}
