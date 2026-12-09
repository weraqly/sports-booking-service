using SportsBooking.Application.Abstractions.Files;

namespace SportsBooking.Infrastructure.Files;

public sealed class LocalFileStorage(string rootPath) : IFileStorage
{
    public const string RequestPath = "/uploads";

    public string RootPath { get; } = Path.GetFullPath(rootPath);

    public async Task<string> SaveAsync(Stream content, string folder, string extension, CancellationToken cancellationToken = default)
    {
        var directory = Path.Combine(RootPath, folder);
        Directory.CreateDirectory(directory);
        var name = $"{Guid.NewGuid():N}{extension}";

        await using (var file = File.Create(Path.Combine(directory, name)))
        {
            await content.CopyToAsync(file, cancellationToken);
        }

        return $"{RequestPath}/{folder}/{name}";
    }

    public Task DeleteAsync(string url, CancellationToken cancellationToken = default)
    {
        if (!url.StartsWith(RequestPath + "/", StringComparison.Ordinal))
        {
            return Task.CompletedTask;
        }

        var path = Path.GetFullPath(Path.Combine(RootPath, url[(RequestPath.Length + 1)..]));

        if (path.StartsWith(RootPath + Path.DirectorySeparatorChar, StringComparison.Ordinal) && File.Exists(path))
        {
            File.Delete(path);
        }

        return Task.CompletedTask;
    }
}
