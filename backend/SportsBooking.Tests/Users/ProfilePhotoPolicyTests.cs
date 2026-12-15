using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Application.Users;

namespace SportsBooking.Tests.Users;

public class ProfilePhotoPolicyTests
{
    private static byte[] Header(params byte[] start)
    {
        var header = new byte[16];
        start.CopyTo(header, 0);
        return header;
    }

    private static byte[] Webp(string riff = "RIFF", string format = "WEBP")
    {
        var header = new byte[16];
        System.Text.Encoding.ASCII.GetBytes(riff).CopyTo(header, 0);
        System.Text.Encoding.ASCII.GetBytes(format).CopyTo(header, 8);
        return header;
    }

    [Fact]
    public void DetectsSupportedFormatsBySignature()
    {
        Assert.Equal(".jpg", ProfilePhotoPolicy.DetectExtension(Header(0xFF, 0xD8, 0xFF, 0xE0), 100));
        Assert.Equal(".png", ProfilePhotoPolicy.DetectExtension(Header(0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A), 100));
        Assert.Equal(".webp", ProfilePhotoPolicy.DetectExtension(Webp(), 100));
    }

    [Fact]
    public void RejectsUnknownTruncatedAndDisguisedFiles()
    {
        Assert.Throws<ValidationException>(() => ProfilePhotoPolicy.DetectExtension("GIF89a"u8.ToArray(), 100));
        Assert.Throws<ValidationException>(() => ProfilePhotoPolicy.DetectExtension(new byte[] { 0xFF, 0xD8 }, 2));
        Assert.Throws<ValidationException>(() => ProfilePhotoPolicy.DetectExtension(Webp(riff: "RIFX"), 100));
        Assert.Throws<ValidationException>(() => ProfilePhotoPolicy.DetectExtension(Webp(format: "WAVE"), 100));
    }

    [Fact]
    public void RejectsEmptyAndOversizedFiles()
    {
        var empty = Assert.Throws<ValidationException>(() => ProfilePhotoPolicy.DetectExtension([], 0));
        var big = Assert.Throws<ValidationException>(() => ProfilePhotoPolicy.DetectExtension(Header(0xFF, 0xD8, 0xFF), ProfilePhotoPolicy.MaxBytes + 1));

        Assert.Contains(ProfilePhotoPolicy.Field, empty.Errors.Keys);
        Assert.Contains(ProfilePhotoPolicy.Field, big.Errors.Keys);
        Assert.Equal(".jpg", ProfilePhotoPolicy.DetectExtension(Header(0xFF, 0xD8, 0xFF), ProfilePhotoPolicy.MaxBytes));
    }
}
