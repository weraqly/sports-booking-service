using SportsBooking.Domain.Enums;

namespace SportsBooking.Domain.Common;

public static class AgeCategoryRules
{
    public const int TeensFrom = 12;
    public const int AdultsFrom = 18;
    public const int SeniorsFrom = 60;

    public static bool Allows(AgeCategory category, int age) => category switch
    {
        AgeCategory.Kids => age < TeensFrom,
        AgeCategory.Teens => age is >= TeensFrom and < AdultsFrom,
        AgeCategory.Adults => age >= AdultsFrom,
        AgeCategory.Seniors => age >= SeniorsFrom,
        _ => false
    };
}
