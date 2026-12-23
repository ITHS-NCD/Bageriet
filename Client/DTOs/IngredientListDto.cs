namespace Client.DTOs;

public class IngredientListDto
{
    public int Id { get; set; }
    public required string ItemNumber { get; set; }
    public required string IngredientName { get; set; }
    public decimal KgPrice { get; set; }
    public required string Supplier { get; set; }
}
