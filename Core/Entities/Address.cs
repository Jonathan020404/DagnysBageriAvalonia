namespace Core.Entities;

public class Address : BaseEntity
{
    public string AddressLine { get; set; } = string.Empty;

    public int PostalCodeId { get; set; }
    public PostalCode PostalCode { get; set; } = null!;

    public ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();
}
