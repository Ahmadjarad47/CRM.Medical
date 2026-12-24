using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed record UpdateServiceRequestPageSettingCommand(int Id, string AnnouncementTextAr, string AnnouncementTextEn, string TitleAr, string TitleEn, string DescriptionAr, string DescriptionEn, bool IsActive) : IRequest<ServiceRequestPageSettingDto>;
