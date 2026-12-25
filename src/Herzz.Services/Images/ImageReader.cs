using Herzz.Model.Exceptions;
using Herzz.Services.Database;
using Microsoft.AspNetCore.Http;

namespace Herzz.Services.Images;

/// <summary>Prihvata samo PNG i JPEG i provjerava stvarni sadržaj, a ne samo naziv fajla.</summary>
public static class ImageReader
{
    public const int MaxBytes = 5 * 1024 * 1024;

    private const string FieldName = "File";

    private static readonly Dictionary<string, byte[]> Signatures = new()
    {
        ["image/png"] = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A],
        ["image/jpeg"] = [0xFF, 0xD8, 0xFF]
    };

    public static async Task<StoredImage> ReadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        if (file.Length > MaxBytes)
        {
            throw new FieldValidationException(FieldName, "Slika može imati najviše 5 MB.");
        }

        using var memory = new MemoryStream();
        await file.CopyToAsync(memory, cancellationToken);
        var content = memory.ToArray();

        if (!Signatures.TryGetValue(file.ContentType, out var signature) || !content.AsSpan().StartsWith(signature))
        {
            throw new FieldValidationException(FieldName, "Odaberite sliku u PNG ili JPEG formatu.");
        }

        return new StoredImage { Content = content, ContentType = file.ContentType };
    }
}
