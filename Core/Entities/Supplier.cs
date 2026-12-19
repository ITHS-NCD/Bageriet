namespace Core.Entities;

public class Supplier : BaseEntity
{
    public required string SupplierName { get; set; }
    public int ContactPersonId { get; set; }
    public int AddressId { get; set; }
    public required ContactPerson ContactPerson { get; set; }
    public required Address Address { get; set; }
    public List<Ingredient> Ingredients { get; set; } = [];
}
