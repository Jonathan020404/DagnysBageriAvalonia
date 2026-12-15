namespace Core.Entities;

public class City : BaseEntity
{
    public string CityName { get; set; } = string.Empty;

    public ICollection<PostalCode> PostalCodes { get; set; } = [];
}
