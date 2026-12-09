using SportsBooking.Application.Common.Exceptions;

namespace SportsBooking.Application.Users;

public static class ProfilePhotoPolicy
{
    public const long MaxBytes = 2 * 1024 * 1024;
    public const string Field = "file";

    private static readonly (string Extension, byte[] Signature, int Offset)[] Signatures =
    [
        (".jpg", [0xFF, 0xD8, 0xFF], 0),
        (".png", [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A], 0),
        (".webp", "WEBP"u8.ToArray(), 8)
    ];

    public static string DetectExtension(ReadOnlySpan<byte> header, long length)
    {
        if (length == 0)
        {
            throw new ValidationException(Field, "The file is empty.");
        }

        if (length > MaxBytes)
        {
            throw new ValidationException(Field, "The photo must not exceed 2 MB.");
        }

        foreach (var (extension, signature, offset) in Signatures)
        {
            if (header.Length >= offset + signature.Length && header.Slice(offset, signature.Length).SequenceEqual(signature))
            {
                if (extension == ".webp" && !header[..4].SequenceEqual("RIFF"u8))
                {
                    continue;
                }

                return extension;
            }
        }

        throw new ValidationException(Field, "Only JPEG, PNG or WebP images are allowed.");
    }
}
