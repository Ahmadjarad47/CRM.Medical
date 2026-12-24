using CRM.Medical.Application.Features.Appointments.Services;
using MediatR;

namespace CRM.Medical.Application.Features.Appointments.CQRS;

public sealed class UpdateAppointmentCommandHandler(IAppointmentService appointments)
    : IRequestHandler<UpdateAppointmentCommand, Unit>
{
    public async Task<Unit> Handle(UpdateAppointmentCommand request, CancellationToken cancellationToken)
    {
        await appointments.UpdateAsync(request, cancellationToken);

        return Unit.Value;
    }
}
