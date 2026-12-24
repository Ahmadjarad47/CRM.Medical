using CRM.Medical.Application.Features.Store.DTOs;
using MediatR;

namespace CRM.Medical.Application.Features.Store.Commands.RemoveStoreCoupon;

public sealed record RemoveStoreCouponCommand(string LabClientId) : IRequest<CartDto>;
