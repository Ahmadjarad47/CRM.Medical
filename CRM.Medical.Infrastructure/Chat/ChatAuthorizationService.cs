using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Chat.Persistence;
using CRM.Medical.Application.Features.Chat.Services;
using CRM.Medical.Application.Features.Users.Constants;
using CRM.Medical.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Chat;

public sealed class ChatAuthorizationService(
    IConversationStore conversations,
    ChatContactDirectory directory,
    UserManager<User> userManager)
    : IChatAuthorizationService
{
    public async Task EnsureActiveParticipantAsync(string userId, Guid conversationId, CancellationToken cancellationToken = default)
    {
        var ok = await conversations.IsActiveParticipantAsync(userId, conversationId, cancellationToken);

        if (!ok)
            throw new ApplicationForbiddenException("You are not an active participant in this conversation.");
    }

    public async Task EnsureCanChatWithPeersAsync(
        string actorUserId,
        IReadOnlyCollection<string> otherUserIds,
        CancellationToken cancellationToken = default)
    {
        var allowedPeerIds = await GetPeerUserIdsActorMayChatAsync(actorUserId, cancellationToken);
        var allowedSet = allowedPeerIds.ToHashSet(StringComparer.Ordinal);

        var distinctPeers = otherUserIds
            .Where(id => !string.Equals(id, actorUserId, StringComparison.Ordinal))
            .Distinct(StringComparer.Ordinal)
            .ToList();

        foreach (var peerId in distinctPeers)
        {
            await RequireActivePeerAsync(peerId, cancellationToken);

            if (!allowedSet.Contains(peerId))
                throw new ApplicationForbiddenException(
                    "You are not allowed to start or join a conversation with one or more selected users.");
        }
    }

    public async Task<IReadOnlyList<string>> GetPeerUserIdsActorMayChatAsync(
        string actorUserId,
        CancellationToken cancellationToken = default)
    {
        var actor = await RequireActiveUserAsync(actorUserId, cancellationToken);
        var roles = await userManager.GetRolesAsync(actor);

        if (roles.Contains(UserRoles.Admin, StringComparer.OrdinalIgnoreCase))
        {
            return await directory.GetAllActiveUserIdsExceptAsync(actorUserId, cancellationToken);
        }

        var candidateIds = new HashSet<string>(StringComparer.Ordinal);

        candidateIds.UnionWith(await directory.GetActiveUserIdsInRoleAsync(UserRoles.Admin, cancellationToken));

        var isDoctor = roles.Contains(UserRoles.Doctor, StringComparer.OrdinalIgnoreCase);
        var isLabPartner = roles.Contains(UserRoles.LabPartner, StringComparer.OrdinalIgnoreCase);
        var isPatientLike = roles.Contains(UserRoles.Patient, StringComparer.OrdinalIgnoreCase)
            || roles.Contains(UserRoles.User, StringComparer.OrdinalIgnoreCase);

        if (isPatientLike)
        {
            if (!string.IsNullOrWhiteSpace(actor.CreatedByUserId))
                candidateIds.Add(actor.CreatedByUserId);

            candidateIds.UnionWith(await directory.GetPatientRelatedProviderIdsAsync(actorUserId, cancellationToken));
        }

        if (isLabPartner)
        {
            candidateIds.UnionWith(await directory.GetCreatedUserIdsAsync(actorUserId, cancellationToken));

            candidateIds.UnionWith(await directory.GetLabRelatedPatientIdsAsync(actorUserId, cancellationToken));

            candidateIds.UnionWith(await directory.GetActiveUserIdsInRoleAsync(UserRoles.Doctor, cancellationToken));
        }

        if (isDoctor)
        {
            candidateIds.UnionWith(await directory.GetCreatedUserIdsAsync(actorUserId, cancellationToken));

            candidateIds.UnionWith(await directory.GetDoctorRelatedPatientIdsAsync(actorUserId, cancellationToken));

            candidateIds.UnionWith(await directory.GetActiveUserIdsInRoleAsync(UserRoles.LabPartner, cancellationToken));
        }

        candidateIds.Remove(actorUserId);
        return await directory.FilterToActiveUserIdsAsync(candidateIds, cancellationToken);
    }

    public async Task<IReadOnlyList<string>> FilterToPeersActorMayChatAsync(
        string actorUserId,
        IReadOnlyCollection<string> candidateUserIds,
        CancellationToken cancellationToken = default)
    {
        var allowedSet = (await GetPeerUserIdsActorMayChatAsync(actorUserId, cancellationToken))
            .ToHashSet(StringComparer.Ordinal);

        var distinct = candidateUserIds
            .Where(id => !string.Equals(id, actorUserId, StringComparison.Ordinal))
            .Distinct(StringComparer.Ordinal)
            .ToList();

        return distinct.Where(allowedSet.Contains).ToList();
    }

    private async Task<User> RequireActiveUserAsync(string userId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await userManager.FindByIdAsync(userId)
            ?? throw new ApplicationUnauthorizedException("Unable to identify the current user.");

        if (!user.IsActive)
            throw new ApplicationForbiddenException("Your account is inactive.");

        return user;
    }

    private async Task RequireActivePeerAsync(string peerId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var peer = await userManager.FindByIdAsync(peerId)
            ?? throw new ApplicationBadRequestException($"User '{peerId}' was not found.");

        if (!peer.IsActive)
            throw new ApplicationBadRequestException($"User '{peerId}' is not active.");
    }
}
