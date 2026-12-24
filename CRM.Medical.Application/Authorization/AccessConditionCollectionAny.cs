namespace CRM.Medical.Application.Authorization;

public sealed record AccessConditionCollectionAny(string Path, AccessConditionNode Condition) : AccessConditionNode;
