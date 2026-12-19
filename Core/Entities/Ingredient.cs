namespace Core.Entities;

public class Ingredient : BaseEntity
{
    public required string ItemNumber { get; set; }
    public required string IngredientName { get; set; }
    public int KgPrice { get; set; }
    public int SupplierId { get; set; }
    public required Supplier Supplier { get; set; }
}
