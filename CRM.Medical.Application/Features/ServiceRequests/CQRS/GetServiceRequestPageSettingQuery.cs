using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Domain.Enums;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed record GetServiceRequestPageSettingQuery(ServiceRequestPageType PageType) : IRequest<ServiceRequestPageSettingDto>;
