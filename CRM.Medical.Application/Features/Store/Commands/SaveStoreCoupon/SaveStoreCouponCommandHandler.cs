using CRM.Medical.Application.Features.Store.DTOs;
using CRM.Medical.Application.Features.Store.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Store.Commands.SaveStoreCoupon;

public sealed class SaveStoreCouponCommandHandler(IStoreCouponService service)
    : IRequestHandler<SaveStoreCouponCommand, CouponDto>
{
    public Task<CouponDto> Handle(SaveStoreCouponCommand request, CancellationToken cancellationToken) =>
        request.Id is { } id
            ? service.UpdateAsync(id, request, cancellationToken)
            : service.CreateAsync(request, cancellationToken);
}
