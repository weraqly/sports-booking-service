using System.ComponentModel.DataAnnotations;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Application.Memberships;

public sealed record MembershipPlanDto(
    MembershipType Type,
    string Title,
    string? Description,
    decimal Price,
    int ValidDays,
    int? Visits,
    bool RequiresCompany);

public sealed record MembershipDto(
    Guid Id,
    MembershipType Type,
    string Title,
    DateTime StartsAt,
    DateTime ExpiresAt,
    int? VisitsLeft,
    decimal Price,
    string? CompanyName,
    bool IsPaid,
    bool IsCancelled,
    bool IsActive);

public sealed record PurchaseMembershipRequest(
    MembershipType Type,
    DateOnly? StartsOn,
    [StringLength(200)] string? CompanyName);

public static class MembershipMappings
{
    public static MembershipDto ToDto(this Membership membership, DateTime now) => new(
        membership.Id,
        membership.Type,
        membership.Title,
        membership.StartsAt,
        membership.ExpiresAt,
        membership.VisitsLeft,
        membership.Price,
        membership.CompanyName,
        membership.IsPaid,
        membership.IsCancelled,
        membership.IsPaid && !membership.IsCancelled && now <= membership.ExpiresAt && (membership.IsUnlimited || membership.VisitsLeft > 0));
}
