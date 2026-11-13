using SportsBooking.Domain.Common;

namespace SportsBooking.Domain.Entities;

public class Trainer : Entity
{
    private Trainer()
    {
    }

    public Trainer(Guid sportTypeId, string fullName, int experienceYears, string? bio = null, string? photoUrl = null)
    {
        Update(sportTypeId, fullName, experienceYears, bio, photoUrl);
    }

    public Guid SportTypeId { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public int ExperienceYears { get; private set; }
    public string? Bio { get; private set; }
    public string? PhotoUrl { get; private set; }

    public SportType? SportType { get; private set; }
    public ICollection<Section> Sections { get; private set; } = [];

    public void Update(Guid sportTypeId, string fullName, int experienceYears, string? bio, string? photoUrl)
    {
        if (experienceYears < 0)
        {
            throw new DomainException("Experience cannot be negative.");
        }

        SportTypeId = sportTypeId;
        FullName = Guard.NotEmpty(fullName, nameof(FullName));
        ExperienceYears = experienceYears;
        Bio = bio;
        PhotoUrl = photoUrl;
    }
}
