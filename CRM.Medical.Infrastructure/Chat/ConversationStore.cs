using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Chat.Persistence;
using CRM.Medical.Domain.Chat;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Chat;

public sealed class ConversationStore(MedicalDbContext db) : IConversationStore
{
    public async Task<Conversation?> FindActiveDirectConversationBetweenAsync(
        string userIdA,
        string userIdB,
        CancellationToken cancellationToken = default)
    {
        var conversationId = await (
            from p1 in db.ConversationParticipants.AsNoTracking()
                .Where(x => x.LeftAt == null && x.UserId == userIdA)
            join p2 in db.ConversationParticipants.AsNoTracking()
                    .Where(x => x.LeftAt == null && x.UserId == userIdB)
                on p1.ConversationId equals p2.ConversationId
            join c in db.Conversations.AsNoTracking() on p1.ConversationId equals c.Id
            where c.Type == ConversationType.Direct
            select c.Id).FirstOrDefaultAsync(cancellationToken);

        if (conversationId == default)
            return null;

        return await db.Conversations
            .Include(c => c.Participants)
            .Include(c => c.Messages.OrderByDescending(m => m.CreatedAt).Take(1))
            .FirstOrDefaultAsync(c => c.Id == conversationId, cancellationToken);
    }

    public Task<Conversation?> GetConversationWithParticipantsAsync(Guid conversationId, CancellationToken cancellationToken = default) =>
        db.Conversations
            .Include(c => c.Participants)
            .FirstOrDefaultAsync(c => c.Id == conversationId, cancellationToken);

    public async Task AddConversationAsync(Conversation conversation, CancellationToken cancellationToken = default)
    {
        await db.Conversations.AddAsync(conversation, cancellationToken);
    }

    public async Task<IReadOnlyList<Conversation>> ListConversationsForUserAsync(
        string userId,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        var query =
            from p in db.ConversationParticipants.AsNoTracking()
            where p.UserId == userId && p.LeftAt == null
            join c in db.Conversations.AsNoTracking() on p.ConversationId equals c.Id
            orderby c.CreatedAt descending
            select c;

        return await query
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> IsActiveParticipantAsync(string userId, Guid conversationId, CancellationToken cancellationToken = default) =>
        db.ConversationParticipants.AnyAsync(
            p => p.ConversationId == conversationId && p.UserId == userId && p.LeftAt == null,
            cancellationToken);

    public async Task<IReadOnlyList<ConversationParticipant>> GetActiveParticipantsAsync(
        Guid conversationId,
        CancellationToken cancellationToken = default) =>
        await db.ConversationParticipants.AsNoTracking()
            .Where(p => p.ConversationId == conversationId && p.LeftAt == null)
            .ToListAsync(cancellationToken);

    public Task<ConversationParticipant?> GetParticipantAsync(string userId, Guid conversationId, CancellationToken cancellationToken = default) =>
        db.ConversationParticipants.FirstOrDefaultAsync(
            p => p.UserId == userId && p.ConversationId == conversationId,
            cancellationToken);

    public Task AddParticipantsAsync(
        IReadOnlyCollection<ConversationParticipant> participants,
        CancellationToken cancellationToken = default) =>
        db.ConversationParticipants.AddRangeAsync(participants, cancellationToken);

    public async Task LeaveConversationAsync(
        string userId,
        Guid conversationId,
        DateTime leftAtUtc,
        CancellationToken cancellationToken = default)
    {
        var participant = await db.ConversationParticipants
            .FirstOrDefaultAsync(
                p => p.UserId == userId && p.ConversationId == conversationId && p.LeftAt == null,
                cancellationToken)
            ?? throw new ApplicationNotFoundException("Conversation participant was not found.");

        participant.LeftAt = leftAtUtc;
        participant.UpdatedAt = leftAtUtc;
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
