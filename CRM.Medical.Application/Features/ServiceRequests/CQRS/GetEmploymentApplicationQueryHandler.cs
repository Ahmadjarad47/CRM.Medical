using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class GetEmploymentApplicationQueryHandler(IEmploymentApplicationService service) : IRequestHandler<GetEmploymentApplicationQuery, EmploymentApplicationRequestDto>
{
    public Task<EmploymentApplicationRequestDto> Handle(GetEmploymentApplicationQuery request, CancellationToken cancellationToken) =>
        service.GetByIdAsync(request.Id, cancellationToken);
}
