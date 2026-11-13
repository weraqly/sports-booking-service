using SportsBooking.Domain.Common;

namespace SportsBooking.Domain.Entities;

public class SportCenter : Entity
{
    private SportCenter()
    {
    }

    public SportCenter(string name, string city, string address, string? phone = null, string? description = null)
    {
        Update(name, city, address, phone, description);
    }

    public string Name { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string? Description { get; private set; }

    public ICollection<Hall> Halls { get; private set; } = [];

    public void Update(string name, string city, string address, string? phone, string? description)
    {
        Name = Guard.NotEmpty(name, nameof(Name));
        City = Guard.NotEmpty(city, nameof(City));
        Address = Guard.NotEmpty(address, nameof(Address));
        Phone = phone;
        Description = description;
    }
}
