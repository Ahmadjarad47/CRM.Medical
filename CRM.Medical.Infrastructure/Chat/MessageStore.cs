using CRM.Medical.Application.Features.Chat.Persistence;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Chat;

public sealed class MessageStore(MedicalDbContext db) : IMessageStore
{
    public Task<Message?> GetMessageAsync(Guid messageId, CancellationToken cancellationToken = default) =>
        db.Messages
            .AsNoTracking()
            .Include(m => m.Conversation)
            .Include(m => m.Attachments)
            .FirstOrDefaultAsync(m => m.Id == messageId, cancellationToken);

    public Task<Message?> GetTrackedMessageAsync(Guid messageId, CancellationToken cancellationToken = default) =>
        db.Messages
            .Include(m => m.Conversation)
            .FirstOrDefaultAsync(m => m.Id == messageId, cancellationToken);

    public async Task<IReadOnlyList<Message>> ListMessagesAsync(
        Guid conversationId,
        DateTime? beforeUtc,
        int take,
        CancellationToken cancellationToken = default)
    {
        var query = db.Messages
            .AsNoTracking()
            .Include(m => m.Attachments)
            .Where(m => m.ConversationId == conversationId);

        if (beforeUtc is { } ts)
            query = query.Where(m => m.CreatedAt < ts);

        return await query
            .OrderByDescending(m => m.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<Guid, Message?>> GetLastMessagesByConversationIdsAsync(
        IReadOnlyCollection<Guid> conversationIds,
        CancellationToken cancellationToken = default)
    {
        if (conversationIds.Count == 0)
            return new Dictionary<Guid, Message?>();

        var ids = conversationIds.ToArray();

        // Avoid GroupBy + ordered FirstOrDefault inside Select — EF Core can throw KeyNotFoundException
        // ("EmptyProjectionMember") when compiling that shape. A NOT EXISTS matches the same ordering rule.
        var lastMessages = await db.Messages
            .AsNoTracking()
            .Where(m => ids.Contains(m.ConversationId))
            .Where(m => !db.Messages.Any(m2 =>
                m2.ConversationId == m.ConversationId
                && (m2.CreatedAt > m.CreatedAt
                    || (m2.CreatedAt == m.CreatedAt && m2.Id > m.Id))))
            .ToListAsync(cancellationToken);

        var dict = conversationIds.ToDictionary(id => id, _ => (Message?)null);
        foreach (var m in lastMessages)
            dict[m.ConversationId] = m;

        return dict;
    }

    public Task<int> CountUnreadForUserAsync(string userId, Guid conversationId, CancellationToken cancellationToken = default) =>
        db.Messages.CountAsync(
            m => m.ConversationId == conversationId
                && m.SenderId != userId
                && !m.Reads.Any(r => r.UserId == userId),
            cancellationToken);

    public async Task AddMessageAsync(Message message, CancellationToken cancellationToken = default)
    {
        await db.Messages.AddAsync(message, cancellationToken);
    }

    public Task<bool> HasUserReadMessageAsync(Guid messageId, string userId, CancellationToken cancellationToken = default) =>
        db.MessageReads.AnyAsync(r => r.MessageId == messageId && r.UserId == userId, cancellationToken);

    public async Task AddMessageReadAsync(MessageRead read, CancellationToken cancellationToken = default)
    {
        await db.MessageReads.AddAsync(read, cancellationToken);
    }

    public Task<MessageAttachment?> GetAttachmentByIdAsync(Guid attachmentId, CancellationToken cancellationToken = default) =>
        db.MessageAttachments
            .Include(a => a.Message)
            .FirstOrDefaultAsync(a => a.Id == attachmentId, cancellationToken);

    public async Task AddMessageAttachmentAsync(MessageAttachment attachment, CancellationToken cancellationToken = default)
    {
        await db.MessageAttachments.AddAsync(attachment, cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
