namespace CRM.Medical.Application.Authorization;

public interface IAccessPolicyEvaluator
{
    Task<IQueryable<TEntity>> ApplyAsync<TEntity>(
        IQueryable<TEntity> query,
        string resource,
        string action,
        CancellationToken cancellationToken);

    Task<bool> CanAccessAsync<TEntity>(
        TEntity entity,
        string resource,
        string action,
        CancellationToken cancellationToken);
}
