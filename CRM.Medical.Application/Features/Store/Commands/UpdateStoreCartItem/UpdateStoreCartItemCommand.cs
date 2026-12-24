using CRM.Medical.Application.Features.Store.DTOs;
using MediatR;

namespace CRM.Medical.Application.Features.Store.Commands.UpdateStoreCartItem;

public sealed record UpdateStoreCartItemCommand(string LabClientId, int ItemId, int Quantity) : IRequest<CartDto>;
