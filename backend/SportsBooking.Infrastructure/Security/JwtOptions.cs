using System.ComponentModel.DataAnnotations;

namespace SportsBooking.Infrastructure.Security;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    [Required, MinLength(32)]
    public string SigningKey { get; set; } = string.Empty;

    [Range(5, 10080)]
    public int ExpiresMinutes { get; set; } = 120;
}
