using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SportsBooking.Application.Users;

namespace SportsBooking.Tests.Api;

public class ProfilePhotoApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly byte[] Png =
    [
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52,
        0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01, 0x08, 0x06, 0x00, 0x00, 0x00, 0x1F, 0x15, 0xC4,
        0x89, 0x00, 0x00, 0x00, 0x0A, 0x49, 0x44, 0x41, 0x54, 0x78, 0x9C, 0x63, 0x00, 0x01, 0x00, 0x00,
        0x05, 0x00, 0x01, 0x0D, 0x0A, 0x2D, 0xB4, 0x00, 0x00, 0x00, 0x00, 0x49, 0x45, 0x4E, 0x44, 0xAE,
        0x42, 0x60, 0x82
    ];

    private static MultipartFormDataContent Form(byte[] bytes, string name, string contentType)
    {
        var file = new ByteArrayContent(bytes);
        file.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        return new MultipartFormDataContent { { file, "file", name } };
    }

    [Fact]
    public async Task Upload_ReplaceAndDeletePhoto()
    {
        var client = await factory.RegisterClientAsync();

        var response = await client.PostAsync("/api/profile/photo", Form(Png, "me.png", "image/png"));
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        var first = (await response.Content.ReadFromJsonAsync<UserDto>(JsonDefaults.Options))!;
        Assert.Matches(@"^/uploads/avatars/[0-9a-f]{32}\.png$", first.PhotoUrl);

        var served = await factory.CreateClient().GetAsync(first.PhotoUrl);
        Assert.Equal(HttpStatusCode.OK, served.StatusCode);
        Assert.Equal(Png, await served.Content.ReadAsByteArrayAsync());

        var second = (await (await client.PostAsync("/api/profile/photo", Form(Png, "me2.png", "image/png"))).Content.ReadFromJsonAsync<UserDto>(JsonDefaults.Options))!;
        Assert.NotEqual(first.PhotoUrl, second.PhotoUrl);
        Assert.Equal(HttpStatusCode.NotFound, (await factory.CreateClient().GetAsync(first.PhotoUrl)).StatusCode);

        var deleted = (await (await client.DeleteAsync("/api/profile/photo")).Content.ReadFromJsonAsync<UserDto>(JsonDefaults.Options))!;
        Assert.Null(deleted.PhotoUrl);
        Assert.Equal(HttpStatusCode.NotFound, (await factory.CreateClient().GetAsync(second.PhotoUrl)).StatusCode);
    }

    [Fact]
    public async Task Upload_RejectsNonImagesAndAnonymous()
    {
        var client = await factory.RegisterClientAsync();

        var fake = await client.PostAsync("/api/profile/photo", Form("<script>alert(1)</script>"u8.ToArray(), "evil.png", "image/png"));
        Assert.Equal(HttpStatusCode.BadRequest, fake.StatusCode);

        var tooBig = new byte[ProfilePhotoPolicy.MaxBytes + 1];
        Png.CopyTo(tooBig, 0);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsync("/api/profile/photo", Form(tooBig, "big.png", "image/png"))).StatusCode);

        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().PostAsync("/api/profile/photo", Form(Png, "me.png", "image/png"))).StatusCode);
    }
}
