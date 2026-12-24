namespace CRM.Medical.Application.Authorization;

public interface IAccessPolicyConditionValidator
{
    AccessPolicyValidationResult Validate<TEntity>(AccessConditionNode? condition);
    AccessPolicyValidationResult Validate(Type entityType, AccessConditionNode? condition);
}
