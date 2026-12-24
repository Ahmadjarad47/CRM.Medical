using CRM.Medical.Application.Common.Storage;
using CRM.Medical.Application.Configuration.S3;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace CRM.Medical.Infrastructure.Storage;

public sealed class FileStorageService(
    IObjectStorageService objectStorage,
    IOptions<S3StorageSettings> options) : IFileStorageService
{
    public Task<string> UploadImageAsync(IFormFile file, CancellationToken cancellationToken = default) =>
        UploadAsync(file, "images", UploadRules.Images, cancellationToken);

    public Task<string> UploadPdfAsync(IFormFile file, CancellationToken cancellationToken = default) =>
        UploadAsync(file, "pdfs", UploadRules.Pdfs, cancellationToken);

    public Task<string> UploadFileAsync(IFormFile file, string folder, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        var target = folder.Trim().Trim('/');
        return UploadAsync(file, target, UploadRules.ForFolder(target), cancellationToken);
    }

    private async Task<string> UploadAsync(
        IFormFile file,
        string folder,
        UploadRules rules,
        CancellationToken cancellationToken)
    {
        rules.Validate(file, options.Value.MaxAttachmentBytes);
        await using var stream = file.OpenReadStream();
        return await objectStorage.UploadAsync(
            stream, UploadContentType.Resolve(file), file.FileName, folder, cancellationToken);
    }
}
