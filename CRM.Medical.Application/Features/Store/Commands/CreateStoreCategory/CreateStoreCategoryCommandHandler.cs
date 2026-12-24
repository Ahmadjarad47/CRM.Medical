using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Store.Commands.CreateStoreCategory;

public sealed class CreateStoreCategoryCommandHandler(IStoreCategoryAdminService service)
    : IRequestHandler<CreateStoreCategoryCommand, ProductCategoryDto>
{
    public Task<ProductCategoryDto> Handle(CreateStoreCategoryCommand request, CancellationToken cancellationToken) =>
        service.CreateAsync(request, cancellationToken);
}
