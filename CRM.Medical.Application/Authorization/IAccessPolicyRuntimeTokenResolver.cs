namespace CRM.Medical.Application.Authorization;

public interface IAccessPolicyRuntimeTokenResolver
{
    object? Resolve(string token, CurrentSubjectContext subject);
}
