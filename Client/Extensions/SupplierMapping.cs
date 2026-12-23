using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class SupplierMapping
{
    public static SupplierListDto MapTo(this Supplier? supplier)
    {
        if (supplier is not null)
        {
            return new SupplierListDto
            {
                Id = supplier.Id,
                SupplierName = supplier.SupplierName,
                FirstName = supplier.ContactPerson.FirstName,
                LastName = supplier.ContactPerson.LastName,
                Email = supplier.ContactPerson.Email,
                Phone = supplier.ContactPerson.Phone,
                Address = supplier.Address.AddressLine,
                PostalCode = supplier.Address.PostalCode.Code,
                City = supplier.Address.PostalCode.City.Name
            };
        }
        else
        {
            return new SupplierListDto
            {
                Id = 0,
                SupplierName = "Saknas",
                FirstName = "Saknas",
                LastName = "Saknas",
                Email = "Saknas",
                Phone = "Saknas",
                Address = "Saknas",
                PostalCode = "Saknas",
                City = "Saknas",
            };
        }
    }



    public static Supplier MapFrom(this SupplierListDto supplierListDto)
    {
        return new Supplier
        {
            Id = supplierListDto.Id,
            SupplierName = supplierListDto.SupplierName,
            Address = new()
            {
                AddressLine = supplierListDto.Address,
                PostalCode = new()
                {
                    Code = supplierListDto.PostalCode,
                    City = new()
                    {
                        Name = supplierListDto.City
                    }
                }
            },
            ContactPerson = new()
            {
                FirstName = supplierListDto.FirstName,
                LastName = supplierListDto.LastName,
                Email = supplierListDto.Email,
                Phone = supplierListDto.Phone
            },
        };
    }


}
