using SportsBooking.Domain.Common;

namespace SportsBooking.Domain.Entities;

public class SportType : Entity
{
    private SportType()
    {
    }

    public SportType(string name, string? description = null)
    {
        Name = Guard.NotEmpty(name, nameof(Name));
        Description = description;
    }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public void Update(string name, string? description)
    {
        Name = Guard.NotEmpty(name, nameof(Name));
        Description = description;
    }
}
