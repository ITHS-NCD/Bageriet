namespace Core.Entities;

public class ContactPerson : BaseEntity
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
    // public int SupplierId { get; set; }
    // public Supplier? Supplier { get; set; }
}
