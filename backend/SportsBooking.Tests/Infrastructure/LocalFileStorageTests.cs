using SportsBooking.Infrastructure.Files;

namespace SportsBooking.Tests.Infrastructure;

public sealed class LocalFileStorageTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), $"sportsbooking-storage-{Guid.NewGuid():N}");
    private readonly string _outside;
    private readonly LocalFileStorage _storage;

    public LocalFileStorageTests()
    {
        Directory.CreateDirectory(_root);
        _outside = Path.Combine(Path.GetTempPath(), $"sportsbooking-outside-{Guid.NewGuid():N}.txt");
        File.WriteAllText(_outside, "keep me");
        _storage = new LocalFileStorage(_root);
    }

    public void Dispose()
    {
        Directory.Delete(_root, true);
        File.Delete(_outside);
    }

    [Fact]
    public async Task Save_WritesFileAndReturnsPublicUrl()
    {
        var url = await _storage.SaveAsync(new MemoryStream([1, 2, 3]), "avatars", ".png");

        Assert.Matches(@"^/uploads/avatars/[0-9a-f]{32}\.png$", url);
        var path = Path.Combine(_root, url["/uploads/".Length..]);
        Assert.Equal([1, 2, 3], await File.ReadAllBytesAsync(path));

        await _storage.DeleteAsync(url);
        Assert.False(File.Exists(path));
    }

    [Theory]
    [InlineData("https://example.com/photo.png")]
    [InlineData("/uploads/../outside.txt")]
    [InlineData("/uploads/avatars/missing.png")]
    public async Task Delete_IgnoresForeignMissingAndEscapingPaths(string url)
    {
        await _storage.DeleteAsync(url);

        Assert.True(File.Exists(_outside));
    }

    [Fact]
    public async Task Delete_CannotRemoveFilesOutsideRoot()
    {
        var relative = Path.GetRelativePath(_root, _outside).Replace(Path.DirectorySeparatorChar, '/');

        await _storage.DeleteAsync($"/uploads/{relative}");

        Assert.True(File.Exists(_outside));
    }
}
