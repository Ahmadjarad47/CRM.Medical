using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed record UpdateEmploymentApplicationStatusCommand(int Id, string Status, string? Notes) : IRequest<EmploymentApplicationRequestDto>;
