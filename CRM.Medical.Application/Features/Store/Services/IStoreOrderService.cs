using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Domain.Enums;

namespace CRM.Medical.Application.Features.Store.Services;

public interface IStoreOrderService
{
    Task<PagedResult<StoreOrderDto>> ListMyOrdersAsync(
        string labClientId,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task<StoreOrderDetailsDto> GetMyOrderAsync(
        string labClientId,
        int id,
        CancellationToken cancellationToken);

    Task<PagedResult<StoreOrderDto>> ListOrdersAsync(
        int page,
        int pageSize,
        string? search,
        StoreOrderStatus? status,
        CancellationToken cancellationToken);

    Task<StoreOrderDetailsDto> GetOrderAsync(int id, CancellationToken cancellationToken);
    Task<StoreOrderDetailsDto> UpdateStatusAsync(int id, StoreOrderStatus status, CancellationToken cancellationToken);
}
