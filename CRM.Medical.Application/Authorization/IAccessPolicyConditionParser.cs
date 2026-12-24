using System.Text.Json;

namespace CRM.Medical.Application.Authorization;

public interface IAccessPolicyConditionParser
{
    AccessConditionNode? Parse(JsonDocument? condition);
}
