using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Store.Commands.SaveStoreProduct;

public sealed class SaveStoreProductCommandHandler(IStoreProductAdminService service)
    : IRequestHandler<SaveStoreProductCommand, ProductDetailsDto>
{
    public Task<ProductDetailsDto> Handle(SaveStoreProductCommand request, CancellationToken cancellationToken) =>
        request.Id is { } id
            ? service.UpdateAsync(id, request, cancellationToken)
            : service.CreateAsync(request, cancellationToken);
}
