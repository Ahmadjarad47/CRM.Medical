using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using MediatR;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed class GetContractServiceRequestQueryHandler(IContractServiceRequestService service) : IRequestHandler<GetContractServiceRequestQuery, ContractServiceRequestDto>
{
    public Task<ContractServiceRequestDto> Handle(GetContractServiceRequestQuery request, CancellationToken cancellationToken) =>
        service.GetByIdAsync(request.Id, cancellationToken);
}
