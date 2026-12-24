using System.Globalization;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace CRM.Medical.Infrastructure.Storage;

/// <summary>The file types one kind of upload accepts, and the checks every upload must pass.</summary>
internal sealed record UploadRules(IReadOnlySet<string> Extensions, IReadOnlySet<string> ContentTypes)
{
    private static readonly HashSet<string> BlockedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".exe", ".bat", ".cmd", ".com", ".msi", ".dll", ".pif", ".scr", ".vbs", ".sh", ".hta", ".ps1", ".jar"
    };

    private static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];
    private static readonly string[] ImageContentTypes = ["image/jpeg", "image/png", "image/gif", "image/webp"];

    public static readonly UploadRules Images = Create(ImageExtensions, ImageContentTypes);

    public static readonly UploadRules Pdfs = Create([".pdf"], ["application/pdf"]);

    public static readonly UploadRules Attachments = Create(
        [.. ImageExtensions, ".pdf", ".doc", ".docx"],
        [
            .. ImageContentTypes,
            "application/pdf",
            "application/msword",
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
        ]);

    /// <summary>Banners, ads and welcome pages also take short videos.</summary>
    public static readonly UploadRules MarketingMedia = Create(
        [.. Attachments.Extensions, ".mp4", ".webm"],
        [.. Attachments.ContentTypes, "video/mp4", "video/webm"]);

    public static UploadRules ForFolder(string folder) =>
        folder.ToLowerInvariant() is "banners" or "ads" or "welcome-pages" ? MarketingMedia : Attachments;

    private static UploadRules Create(string[] extensions, string[] contentTypes) => new(
        extensions.ToHashSet(StringComparer.OrdinalIgnoreCase),
        contentTypes.ToHashSet(StringComparer.OrdinalIgnoreCase));

    public void Validate(IFormFile file, long maxBytes)
    {
        if (file.Length <= 0)
            throw Invalid("File is empty.");
        if (file.Length > maxBytes)
            throw Invalid($"File must not exceed {maxBytes.ToString(CultureInfo.InvariantCulture)} bytes.");

        var extension = Path.GetExtension(file.FileName);
        if (BlockedExtensions.Contains(extension))
            throw Invalid("This file type is not allowed.");
        if (!Extensions.Contains(extension))
            throw Invalid("File extension is not allowed.");

        // Browsers may send no type or a generic one; the extension check above still applies.
        var isGeneric = string.IsNullOrWhiteSpace(file.ContentType)
            || file.ContentType.Equals("application/octet-stream", StringComparison.OrdinalIgnoreCase);
        if (!isGeneric && !ContentTypes.Contains(file.ContentType))
            throw Invalid("Content type is not allowed for this upload.");
    }

    private static ValidationException Invalid(string message) =>
        new([new FluentValidation.Results.ValidationFailure(nameof(IFormFile), message)]);
}
