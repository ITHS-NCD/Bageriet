using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class SupplierMapping
{
    public static SupplierListDto MapTo(this Supplier supplier)
    {
        return new SupplierListDto
        {
            Id = supplier.Id,
            SupplierName = supplier.SupplierName,
            FirstName = supplier.ContactPerson.FirstName,
            LastName = supplier.ContactPerson.LastName,
            Email = supplier.ContactPerson.Email,
            Phone = supplier.ContactPerson.Phone
        };
    }
}
