using CRM.Medical.Application.Features.Store.DTOs;

namespace CRM.Medical.Application.Features.Store.Services;

public interface ICartService
{
    Task<CartDto> GetAsync(string labClientId, CancellationToken cancellationToken);
    Task<CartDto> AddItemAsync(string labClientId, int productId, int quantity, CancellationToken cancellationToken);
    Task<CartDto> UpdateItemAsync(string labClientId, int cartItemId, int quantity, CancellationToken cancellationToken);
    Task RemoveItemAsync(string labClientId, int cartItemId, CancellationToken cancellationToken);
    Task<CartDto> ApplyCouponAsync(string labClientId, string code, CancellationToken cancellationToken);
    Task<CartDto> RemoveCouponAsync(string labClientId, CancellationToken cancellationToken);
}
