namespace Core.Entities;

public class ContactPerson : BaseEntity
{
    public required string FirstName { get; set; }
    public required string LastMame { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
    public int AddressId { get; set; }
    public required Address Address { get; set; }
}
