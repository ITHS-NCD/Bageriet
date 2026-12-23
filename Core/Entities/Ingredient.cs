namespace Core.Entities;

public class Ingredient : BaseEntity
{
    public required string ItemNumber { get; set; }
    public required string IngredientName { get; set; }
    public decimal KgPrice { get; set; }
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
}
