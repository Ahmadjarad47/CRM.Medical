namespace CRM.Medical.Application.Authorization;

public interface ICurrentSubjectAccessor
{
    Task<CurrentSubjectContext> GetCurrentAsync(CancellationToken cancellationToken);
}
