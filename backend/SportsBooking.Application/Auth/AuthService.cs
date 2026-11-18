using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Abstractions.Security;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Application.Users;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Auth;

public class AuthService(
    IUserRepository users,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    ITokenService tokenService) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        PasswordPolicy.Validate(request.Password, nameof(request.Password));

        if (await users.EmailExistsAsync(request.Email, cancellationToken))
        {
            throw new ConflictException("A user with this email already exists.");
        }

        var user = new User(request.Email, passwordHasher.Hash(request.Password), request.FullName);
        user.UpdateProfile(request.FullName, request.Phone, null, null);

        await users.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return CreateResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await users.GetByEmailAsync(request.Email, cancellationToken);

        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        return CreateResponse(user);
    }

    private AuthResponse CreateResponse(User user)
    {
        var token = tokenService.CreateToken(user);
        return new AuthResponse(token.Token, token.ExpiresAt, user.ToDto());
    }
}
