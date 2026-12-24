using System.Text.Json;

namespace CRM.Medical.Application.Authorization;

public sealed record AccessConditionPredicate(string Field, string Operator, JsonElement? Value) : AccessConditionNode;
