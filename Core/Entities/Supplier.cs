namespace Core.Entities;

public class Supplier : BaseEntity
{
    public required string SupplierName { get; set; }
    public List<Ingredient> Ingredients { get; set; } = [];
    public List<Address> Addresses { get; set; } = [];
}
