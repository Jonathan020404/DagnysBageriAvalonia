using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class SupplierMapping
{
    public static SupplierListDTO MapTo(this Supplier supplier)
    {
        return new SupplierListDTO
        {
            Id = supplier.Id,
            SupplierName = supplier.SupplierName,
            ContactPerson = supplier.ContactPerson,
            Phone = supplier.Phone,
            Email = supplier.Email,
            Address = supplier.Address.AddressLine,
            PostalCode = supplier.Address.PostalCode.Code,
            City = supplier.Address.PostalCode.City.CityName,
        };
    }
}
