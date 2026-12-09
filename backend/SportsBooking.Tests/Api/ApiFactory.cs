using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using SportsBooking.Application.Auth;
using SportsBooking.Application.Users;

namespace SportsBooking.Tests.Api;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@sportsbooking.local";
    public const string AdminPassword = "Admin12345";
    public const string UserEmail = "user@sportsbooking.local";
    public const string UserPassword = "User12345";

    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"sportsbooking-tests-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:Default", $"Data Source={_databasePath};Pooling=False");
        builder.UseSetting("Booking:LifecycleWorkerEnabled", "false");
        builder.UseSetting("Notifications:ReminderWorkerEnabled", "false");
        builder.UseSetting("Storage:UploadsPath", Path.Combine(Path.GetTempPath(), $"sportsbooking-uploads-{Guid.NewGuid():N}"));
    }

    public async Task<HttpClient> RegisterClientAsync(DateOnly? dateOfBirth = null)
    {
        var email = $"user-{Guid.NewGuid():N}@test.com";
        var anonymous = CreateClient();
        var response = await anonymous.PostAsJsonAsync("/api/auth/register", new RegisterRequest(email, "Secret123", "Test User", null));
        response.EnsureSuccessStatusCode();
        var client = await CreateAuthorizedClientAsync(email, "Secret123");

        if (dateOfBirth is { } birth)
        {
            var update = await client.PutAsJsonAsync("/api/profile", new UpdateProfileRequest("Test User", null, birth, null));
            update.EnsureSuccessStatusCode();
        }

        return client;
    }

    public async Task<HttpClient> CreateAuthorizedClientAsync(string email, string password)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));
        response.EnsureSuccessStatusCode();
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>(JsonDefaults.Options);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
        return client;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (File.Exists(_databasePath))
        {
            File.Delete(_databasePath);
        }
    }
}
