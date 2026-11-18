using System.Security.Claims;
using SportsBooking.Application.Abstractions.Security;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Enums;
using SportsBooking.Infrastructure.Security;

namespace SportsBooking.Api.Security;

public class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public Guid? Id =>
        Guid.TryParse(Principal?.FindFirstValue(JwtClaimNames.Subject), out var id) ? id : null;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    public bool IsAdmin => Principal?.IsInRole(nameof(UserRole.Admin)) == true;

    public Guid RequiredId => Id ?? throw new UnauthorizedException("Authentication is required.");
}
