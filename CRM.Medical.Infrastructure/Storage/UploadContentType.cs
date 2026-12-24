using Microsoft.AspNetCore.Http;

namespace CRM.Medical.Infrastructure.Storage;

internal static class UploadContentType
{
    /// <summary>The browser's content type, or one derived from the extension when it sent nothing useful.</summary>
    public static string Resolve(IFormFile file)
    {
        if (!string.IsNullOrWhiteSpace(file.ContentType)
            && !file.ContentType.Equals("application/octet-stream", StringComparison.OrdinalIgnoreCase))
        {
            return file.ContentType;
        }

        return Path.GetExtension(file.FileName).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".mp4" => "video/mp4",
            ".webm" => "video/webm",
            _ => "application/octet-stream"
        };
    }
}
