using CRM.Medical.Application.Features.TestResults.Services;
using MediatR;

namespace CRM.Medical.Application.Features.TestResults.CQRS;

public sealed class UpdateTestResultCommandHandler(ITestResultService testResults)
    : IRequestHandler<UpdateTestResultCommand, Unit>
{
    public async Task<Unit> Handle(UpdateTestResultCommand request, CancellationToken cancellationToken)
    {
        await testResults.UpdateAsync(request, cancellationToken);
        return Unit.Value;
    }
}
