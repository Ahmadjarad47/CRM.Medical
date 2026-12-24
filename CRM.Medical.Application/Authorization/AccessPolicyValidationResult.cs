namespace CRM.Medical.Application.Authorization;

public sealed class AccessPolicyValidationResult
{
    public bool IsValid => Errors.Count == 0;
    public List<string> Errors { get; } = [];
}
