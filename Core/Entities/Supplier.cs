namespace Core.Entities;

public class Supplier : BaseEntity
{
    public required string SupplierName { get; set; }
    public List<Ingredient> Ingredients { get; set; } = [];
}
