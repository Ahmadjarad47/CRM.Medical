using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Application.Features.Chat.Persistence;

/// <summary>Conversations and who takes part in them.</summary>
public interface IConversationStore
{
    Task<Conversation?> FindActiveDirectConversationBetweenAsync(string userIdA, string userIdB, CancellationToken cancellationToken = default);

    Task<Conversation?> GetConversationWithParticipantsAsync(Guid conversationId, CancellationToken cancellationToken = default);

    Task AddConversationAsync(Conversation conversation, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Conversation>> ListConversationsForUserAsync(string userId, int skip, int take, CancellationToken cancellationToken = default);

    Task<bool> IsActiveParticipantAsync(string userId, Guid conversationId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ConversationParticipant>> GetActiveParticipantsAsync(Guid conversationId, CancellationToken cancellationToken = default);

    Task<ConversationParticipant?> GetParticipantAsync(string userId, Guid conversationId, CancellationToken cancellationToken = default);

    Task AddParticipantsAsync(IReadOnlyCollection<ConversationParticipant> participants, CancellationToken cancellationToken = default);

    Task LeaveConversationAsync(string userId, Guid conversationId, DateTime leftAtUtc, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
