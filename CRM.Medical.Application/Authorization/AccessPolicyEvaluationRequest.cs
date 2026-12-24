namespace CRM.Medical.Application.Authorization;

public sealed record AccessPolicyEvaluationRequest(string Resource, string Action);
