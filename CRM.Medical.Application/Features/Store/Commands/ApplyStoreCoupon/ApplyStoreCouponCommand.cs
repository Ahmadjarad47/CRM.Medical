using CRM.Medical.Application.Features.Store.DTOs;
using MediatR;

namespace CRM.Medical.Application.Features.Store.Commands.ApplyStoreCoupon;

public sealed record ApplyStoreCouponCommand(string LabClientId, string Code) : IRequest<CartDto>;
