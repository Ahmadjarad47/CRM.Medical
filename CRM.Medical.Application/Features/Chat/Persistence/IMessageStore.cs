using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Application.Features.Chat.Persistence;

/// <summary>Messages with their attachments and read receipts.</summary>
public interface IMessageStore
{
    Task<Message?> GetMessageAsync(Guid messageId, CancellationToken cancellationToken = default);

    Task<Message?> GetTrackedMessageAsync(Guid messageId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Message>> ListMessagesAsync(Guid conversationId, DateTime? beforeUtc, int take, CancellationToken cancellationToken = default);

    Task<Dictionary<Guid, Message?>> GetLastMessagesByConversationIdsAsync(IReadOnlyCollection<Guid> conversationIds, CancellationToken cancellationToken = default);

    Task<int> CountUnreadForUserAsync(string userId, Guid conversationId, CancellationToken cancellationToken = default);

    Task AddMessageAsync(Message message, CancellationToken cancellationToken = default);

    Task<bool> HasUserReadMessageAsync(Guid messageId, string userId, CancellationToken cancellationToken = default);

    Task AddMessageReadAsync(MessageRead read, CancellationToken cancellationToken = default);

    Task<MessageAttachment?> GetAttachmentByIdAsync(Guid attachmentId, CancellationToken cancellationToken = default);

    Task AddMessageAttachmentAsync(MessageAttachment attachment, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
