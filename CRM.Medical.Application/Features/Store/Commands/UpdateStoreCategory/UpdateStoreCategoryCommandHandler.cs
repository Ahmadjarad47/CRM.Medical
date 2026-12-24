using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Store.Commands.UpdateStoreCategory;

public sealed class UpdateStoreCategoryCommandHandler(IStoreCategoryAdminService service)
    : IRequestHandler<UpdateStoreCategoryCommand, ProductCategoryDto>
{
    public Task<ProductCategoryDto> Handle(UpdateStoreCategoryCommand request, CancellationToken cancellationToken) =>
        service.UpdateAsync(request, cancellationToken);
}
