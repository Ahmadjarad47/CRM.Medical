using CRM.Medical.Application.Common.Storage;
using CRM.Medical.Domain.Chat;
using CRM.Medical.RealTime.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;

namespace CRM.Medical.RealTime.Hubs;

/// <summary>Stores the file sent inside a chat message, if there is one.</summary>
public sealed class ChatMessageAttachmentUploader(IFileStorageService fileStorage)
{
    public async Task<string?> UploadAsync(SendMessageRequest request, CancellationToken cancellationToken)
    {
        if (request.FileContent is not { Length: > 0 } content)
            return null;
        if (string.IsNullOrWhiteSpace(request.FileName))
            throw new HubException("FILE_NAME_REQUIRED");
        if (request.MessageType is not (ChatMessageType.File or ChatMessageType.Image))
            throw new HubException("FILE_MESSAGE_TYPE_REQUIRED");

        await using var stream = new MemoryStream(content, writable: false);
        var file = new FormFile(stream, 0, content.Length, "file", Path.GetFileName(request.FileName))
        {
            Headers = new HeaderDictionary(),
            ContentType = string.IsNullOrWhiteSpace(request.ContentType)
                ? "application/octet-stream"
                : request.ContentType
        };

        return request.MessageType == ChatMessageType.Image
            ? await fileStorage.UploadImageAsync(file, cancellationToken)
            : await fileStorage.UploadFileAsync(file, "chat/messages", cancellationToken);
    }
}
