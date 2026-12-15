namespace Core.Entities;

public class PostalCode : BaseEntity
{
    public string Code { get; set; } = string.Empty;

    public int CityId { get; set; }
    public City City { get; set; } = null!;

    public ICollection<Address> Addresses { get; set; } = new List<Address>();
}
