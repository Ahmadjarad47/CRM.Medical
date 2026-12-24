using CRM.Medical.Application.Features.Store.Commands.SaveStoreProduct;
using CRM.Medical.Application.Features.Store.DTOs;

namespace CRM.Medical.Application.Features.Store.Services;

public interface IStoreProductAdminService
{
    Task<ProductDetailsDto> CreateAsync(SaveStoreProductCommand command, CancellationToken cancellationToken);
    Task<ProductDetailsDto> UpdateAsync(int id, SaveStoreProductCommand command, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
