using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace TeknikServisSistemi.Application.Services; // Kendi katman namespace'inle uyumlu tut

public sealed class ServiceMediaStorageService
{
    private readonly string _rootStoragePath;
    private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    public ServiceMediaStorageService(IWebHostEnvironment env)
    {
        // Linux/Nginx veya Windows dağıtımında web root varsa altına, yoksa ContentRootPath/uploads altına yazar
        var baseWebPath = !string.IsNullOrWhiteSpace(env.WebRootPath)
            ? env.WebRootPath
            : Path.Combine(env.ContentRootPath, "wwwroot");

        _rootStoragePath = Path.Combine(baseWebPath, "uploads", "services");
    }

    public async Task<string> SaveBeforePhotoAsync(
        int serviceTicketId,
        string? fileName,
        string base64Content,
        CancellationToken cancellationToken = default)
    {
        var (bytes, extension) = DecodeBase64Image(base64Content, fileName, defaultExtension: ".jpg");

        var ticketFolder = Path.Combine(_rootStoragePath, serviceTicketId.ToString(), "before");
        Directory.CreateDirectory(ticketFolder);

        var uniqueName = $"before_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{RandomHex(4)}{extension}";
        var physicalPath = Path.Combine(ticketFolder, uniqueName);

        await File.WriteAllBytesAsync(physicalPath, bytes, cancellationToken);

        return $"/uploads/services/{serviceTicketId}/before/{uniqueName}";
    }

    public async Task<string> SaveSignatureAsync(
        int serviceTicketId,
        string base64Signature,
        CancellationToken cancellationToken = default)
    {
        var (bytes, extension) = DecodeBase64Image(base64Signature, "signature.png", defaultExtension: ".png");

        var ticketFolder = Path.Combine(_rootStoragePath, serviceTicketId.ToString());
        Directory.CreateDirectory(ticketFolder);

        var fileName = $"signature_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{RandomHex(3)}{extension}";
        var physicalPath = Path.Combine(ticketFolder, fileName);

        await File.WriteAllBytesAsync(physicalPath, bytes, cancellationToken);

        return $"/uploads/services/{serviceTicketId}/{fileName}";
    }

    private static (byte[] Bytes, string Extension) DecodeBase64Image(
        string rawBase64,
        string? originalFileName,
        string defaultExtension)
    {
        if (string.IsNullOrWhiteSpace(rawBase64))
            throw new ArgumentException("Görsel verisi boş olamaz.");

        var cleanBase64 = rawBase64.Trim();
        string? mimeExtension = null;

        // "data:image/png;base64,iVBORw0..." biçimini ayıkla
        var dataUriMatch = Regex.Match(cleanBase64, @"^data:image/(?<ext>[a-zA-Z0-9+.-]+);base64,(?<data>.+)$");
        if (dataUriMatch.Success)
        {
            var extRaw = dataUriMatch.Groups["ext"].Value.ToLowerInvariant();
            mimeExtension = extRaw == "jpeg" ? ".jpg" : $".{extRaw}";
            cleanBase64 = dataUriMatch.Groups["data"].Value;
        }

        // Satır sonları veya boşlukları temizle
        cleanBase64 = Regex.Replace(cleanBase64, @"\s+", string.Empty);

        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(cleanBase64);
        }
        catch (FormatException ex)
        {
            throw new ArgumentException("Geçersiz Base64 görsel formatı.", ex);
        }

        if (bytes.Length == 0)
            throw new ArgumentException("Boş görsel dosyası kaydedilemez.");

        var fileExt = !string.IsNullOrWhiteSpace(originalFileName)
            ? Path.GetExtension(originalFileName)
            : null;

        var chosenExt = !string.IsNullOrWhiteSpace(fileExt) && AllowedImageExtensions.Contains(fileExt)
            ? fileExt.ToLowerInvariant()
            : (!string.IsNullOrWhiteSpace(mimeExtension) && AllowedImageExtensions.Contains(mimeExtension)
                ? mimeExtension
                : defaultExtension);

        if (chosenExt == ".jpeg")
            chosenExt = ".jpg";

        return (bytes, chosenExt);
    }

    private static string RandomHex(int byteCount)
    {
        var buffer = RandomNumberGenerator.GetBytes(byteCount);
        return Convert.ToHexString(buffer).ToLowerInvariant();
    }
}
