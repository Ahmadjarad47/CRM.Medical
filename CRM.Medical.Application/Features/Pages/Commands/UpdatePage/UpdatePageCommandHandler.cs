using CRM.Medical.Application.Abstractions;
using CRM.Medical.Application.Common.Time;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Pages.DTOs;
using CRM.Medical.Domain.Entities;
using MediatR;

namespace CRM.Medical.Application.Features.Pages.Commands.UpdatePage;

public sealed class UpdatePageCommandHandler(
    IPageRepository pages,
    IDateTimeProvider dateTimeProvider,
    ICurrentUserAccessor currentUser)
    : IRequestHandler<UpdatePageCommand, PageDto>
{
    public async Task<PageDto> Handle(UpdatePageCommand request, CancellationToken cancellationToken)
    {
        var entity = await pages.GetByIdWithDetailsForUpdateAsync(request.Id, cancellationToken)
            ?? throw new ApplicationNotFoundException($"Page '{request.Id}' was not found.");

        var now = dateTimeProvider.UtcNow;
        var templateKey = request.TemplateKey.Trim();
        var publishStatus = PageFeatureHelpers.NormalizeStatus(request.PublishStatus);

        await PageWriteChecks.EnsureValidAsync(
            pages, templateKey, request.ParentId, request.Translations, request.Id, cancellationToken);

        var (publishScheduledAt, publishedAt) = PageInputMapper.ResolvePublishingDates(
            publishStatus,
            request.PublishScheduledAt,
            request.PublishedAt,
            now);

        entity.TemplateKey = templateKey;
        entity.ParentId = request.ParentId;
        entity.Order = request.Order;
        entity.PublishStatus = publishStatus;
        entity.PublishScheduledAt = publishScheduledAt;
        entity.PublishedAt = publishedAt;
        entity.IsVisibleInNav = request.IsVisibleInNav;
        entity.IsActive = request.IsActive;
        entity.VisibleToRoles = PageFeatureHelpers.NormalizeVisibleToRoles(request.VisibleToRoles).ToList();
        entity.UpdatedByUserId = string.IsNullOrWhiteSpace(currentUser.UserId) ? entity.UpdatedByUserId : currentUser.UserId!.Trim();
        entity.UpdatedAt = now;

        entity.Translations.Clear();
        foreach (var translation in request.Translations.Select(PageInputMapper.MapTranslation))
            entity.Translations.Add(translation);

        entity.ContentBlocks.Clear();
        foreach (var block in request.ContentBlocks.Select(b => PageInputMapper.MapContentBlock(b, now)))
            entity.ContentBlocks.Add(block);

        var versionNumber = entity.Versions.Count == 0
            ? 1
            : entity.Versions.Max(v => v.VersionNumber) + 1;

        var versionCreatedBy = string.IsNullOrWhiteSpace(currentUser.UserId)
            ? entity.CreatedByUserId
            : currentUser.UserId!.Trim();

        entity.Versions.Add(new ContentVersion
        {
            VersionNumber = versionNumber,
            SnapshotData = PageSnapshot.BuildSnapshot(entity),
            ChangeNotes = string.IsNullOrWhiteSpace(request.ChangeNotes) ? "Updated page content" : request.ChangeNotes.Trim(),
            CreatedByUserId = versionCreatedBy,
            CreatedAt = now
        });

        await pages.UpdateAsync(entity, cancellationToken);
        return entity.ToDto();
    }
}
