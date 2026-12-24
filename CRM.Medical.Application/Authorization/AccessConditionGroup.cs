namespace CRM.Medical.Application.Authorization;

public sealed record AccessConditionGroup(IReadOnlyList<AccessConditionNode> All, IReadOnlyList<AccessConditionNode> Any) : AccessConditionNode;
