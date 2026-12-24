using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed record SaveVacantJobCommand(int? Id, string TitleAr, string TitleEn, string? DescriptionAr, string? DescriptionEn, bool IsActive, int SortOrder) : IRequest<VacantJobDto>;
