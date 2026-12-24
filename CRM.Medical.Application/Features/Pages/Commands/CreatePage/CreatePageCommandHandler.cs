using CRM.Medical.Application.Abstractions;
using CRM.Medical.Application.Common.Time;
using CRM.Medical.Application.Features.Pages.DTOs;
using CRM.Medical.Domain.Entities;
using MediatR;

namespace CRM.Medical.Application.Features.Pages.Commands.CreatePage;

public sealed class CreatePageCommandHandler(
    IPageRepository pages,
    IDateTimeProvider dateTimeProvider,
    ICurrentUserAccessor currentUser)
    : IRequestHandler<CreatePageCommand, PageDto>
{
    public async Task<PageDto> Handle(CreatePageCommand request, CancellationToken cancellationToken)
    {
        var now = dateTimeProvider.UtcNow;
        var templateKey = request.TemplateKey.Trim();
        var publishStatus = PageFeatureHelpers.NormalizeStatus(request.PublishStatus);

        await PageWriteChecks.EnsureValidAsync(
            pages, templateKey, request.ParentId, request.Translations, null, cancellationToken);

        var (publishScheduledAt, publishedAt) = PageInputMapper.ResolvePublishingDates(
            publishStatus,
            request.PublishScheduledAt,
            request.PublishedAt,
            now);

        var createdByUserId = string.IsNullOrWhiteSpace(currentUser.UserId)
            ? "system"
            : currentUser.UserId!.Trim();

        var entity = new Page
        {
            TemplateKey = templateKey,
            ParentId = request.ParentId,
            Order = request.Order,
            PublishStatus = publishStatus,
            PublishScheduledAt = publishScheduledAt,
            PublishedAt = publishedAt,
            IsVisibleInNav = request.IsVisibleInNav,
            IsActive = request.IsActive,
            VisibleToRoles = PageFeatureHelpers.NormalizeVisibleToRoles(request.VisibleToRoles).ToList(),
            CreatedByUserId = createdByUserId,
            CreatedAt = now,
            Translations = request.Translations.Select(PageInputMapper.MapTranslation).ToList(),
            ContentBlocks = request.ContentBlocks.Select(b => PageInputMapper.MapContentBlock(b, now)).ToList()
        };

        entity.Versions.Add(new ContentVersion
        {
            VersionNumber = 1,
            SnapshotData = PageSnapshot.BuildSnapshot(entity),
            ChangeNotes = string.IsNullOrWhiteSpace(request.ChangeNotes) ? "Initial version" : request.ChangeNotes.Trim(),
            CreatedByUserId = createdByUserId,
            CreatedAt = now
        });

        await pages.AddAsync(entity, cancellationToken);
        return entity.ToDto();
    }
}
