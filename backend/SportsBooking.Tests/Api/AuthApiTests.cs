using System.Net;
using System.Net.Http.Json;
using SportsBooking.Application.Auth;
using SportsBooking.Application.Users;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Tests.Api;

public class AuthApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static string UniqueEmail() => $"user-{Guid.NewGuid():N}@test.com";

    [Fact]
    public async Task Register_ThenMe_ReturnsProfile()
    {
        var client = factory.CreateClient();
        var email = UniqueEmail();

        var register = await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest(email, "Secret123", "Іван Петренко", "+380501112233"));
        Assert.Equal(HttpStatusCode.Created, register.StatusCode);
        var auth = await register.Content.ReadFromJsonAsync<AuthResponse>(JsonDefaults.Options);
        Assert.False(string.IsNullOrEmpty(auth!.AccessToken));
        Assert.Equal(UserRole.User, auth.User.Role);

        client.DefaultRequestHeaders.Authorization = new("Bearer", auth.AccessToken);
        var me = await client.GetFromJsonAsync<UserDto>("/api/auth/me", JsonDefaults.Options);

        Assert.Equal(email, me!.Email);
        Assert.Equal("Іван Петренко", me.FullName);
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsConflict()
    {
        var client = factory.CreateClient();
        var request = new RegisterRequest(UniqueEmail(), "Secret123", "Test User", null);

        await client.PostAsJsonAsync("/api/auth/register", request);
        var second = await client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Theory]
    [InlineData("not-an-email", "Secret123")]
    [InlineData("valid@test.com", "short1")]
    [InlineData("valid2@test.com", "onlyletters")]
    public async Task Register_InvalidData_ReturnsBadRequest(string email, string password)
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/register", new RegisterRequest(email, password, "Test User", null));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorized()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(ApiFactory.UserEmail, "Wrong12345"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Profile_WithoutToken_ReturnsUnauthorized()
    {
        var response = await factory.CreateClient().GetAsync("/api/profile");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Profile_UpdateAndChangePassword_Works()
    {
        var anonymous = factory.CreateClient();
        var email = UniqueEmail();
        await anonymous.PostAsJsonAsync("/api/auth/register", new RegisterRequest(email, "Secret123", "Old Name", null));
        var client = await factory.CreateAuthorizedClientAsync(email, "Secret123");

        var update = await client.PutAsJsonAsync("/api/profile", new UpdateProfileRequest("New Name", "+380671234567", new DateOnly(1999, 5, 1), "yoga, swimming"));
        var profile = await update.Content.ReadFromJsonAsync<UserDto>(JsonDefaults.Options);
        Assert.Equal("New Name", profile!.FullName);
        Assert.Equal(new DateOnly(1999, 5, 1), profile.DateOfBirth);

        var wrong = await client.PutAsJsonAsync("/api/profile/password", new ChangePasswordRequest("Bad12345", "Newpass123"));
        Assert.Equal(HttpStatusCode.BadRequest, wrong.StatusCode);

        var change = await client.PutAsJsonAsync("/api/profile/password", new ChangePasswordRequest("Secret123", "Newpass123"));
        Assert.Equal(HttpStatusCode.NoContent, change.StatusCode);

        var login = await anonymous.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "Newpass123"));
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
    }

    [Fact]
    public async Task AdminUsers_ForbiddenForUser_AllowedForAdmin()
    {
        var user = await factory.CreateAuthorizedClientAsync(ApiFactory.UserEmail, ApiFactory.UserPassword);
        var admin = await factory.CreateAuthorizedClientAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);

        Assert.Equal(HttpStatusCode.Forbidden, (await user.GetAsync("/api/admin/users")).StatusCode);

        var users = await admin.GetFromJsonAsync<List<UserDto>>("/api/admin/users?search=демо", JsonDefaults.Options);
        var demo = Assert.Single(users!, u => u.Email == ApiFactory.UserEmail);

        var promote = await admin.PutAsJsonAsync($"/api/admin/users/{demo.Id}/role", new ChangeRoleRequest("Admin"));
        var promoted = await promote.Content.ReadFromJsonAsync<UserDto>(JsonDefaults.Options);
        Assert.Equal(UserRole.Admin, promoted!.Role);

        var demote = await admin.PutAsJsonAsync($"/api/admin/users/{demo.Id}/role", new ChangeRoleRequest("User"));
        Assert.Equal(HttpStatusCode.OK, demote.StatusCode);
    }
}
