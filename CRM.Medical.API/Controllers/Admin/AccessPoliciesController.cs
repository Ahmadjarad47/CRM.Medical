using System.Text.Json;
using CRM.Medical.API.Contracts.Admin.AccessPolicies;
using CRM.Medical.Application.Authorization;
using CRM.Medical.Domain.Entities;

namespace CRM.Medical.API.Controllers.Admin;

[Route("api/admin/access-policies")]
public sealed class AccessPoliciesController(
    IAccessPolicyAdminService policies,
    IAccessPolicyTableCatalog tables) : AdminBaseController
{
    [HttpGet]
    public Task<IReadOnlyList<AccessPolicy>> List(CancellationToken cancellationToken) =>
        policies.ListAsync(cancellationToken);

    [HttpGet("tables")]
    public ActionResult<IReadOnlyList<AccessPolicyTableMetadataResponse>> GetTables() => Ok(tables.ListTables());

    [HttpGet("tables/{tableName}/fields")]
    public ActionResult<IReadOnlyList<AccessPolicyColumnMetadataResponse>> GetTableFields(string tableName)
    {
        var table = tables.ListTables()
            .FirstOrDefault(x => string.Equals(x.TableName, tableName, StringComparison.OrdinalIgnoreCase));

        return table is null
            ? NotFound(new { Message = $"Table '{tableName}' was not found." })
            : Ok(table.Columns);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AccessPolicy>> GetById(Guid id, CancellationToken cancellationToken) =>
        Ok(await policies.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<AccessPolicy>> Create(
        AccessPolicyUpsertRequest request,
        CancellationToken cancellationToken)
    {
        var policy = await policies.CreateAsync(Map(request), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = policy.Id }, policy);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<AccessPolicy>> Update(
        Guid id,
        AccessPolicyUpsertRequest request,
        CancellationToken cancellationToken) =>
        Ok(await policies.UpdateAsync(id, Map(request), cancellationToken));

    [HttpPatch("{id:guid}/enable")]
    public async Task<IActionResult> Enable(Guid id, CancellationToken cancellationToken)
    {
        await policies.SetEnabledAsync(id, isEnabled: true, cancellationToken);
        return NoContent();
    }

    [HttpPatch("{id:guid}/disable")]
    public async Task<IActionResult> Disable(Guid id, CancellationToken cancellationToken)
    {
        await policies.SetEnabledAsync(id, isEnabled: false, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await policies.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPost("validate")]
    public ActionResult<object> Validate(AccessPolicyUpsertRequest request)
    {
        var result = policies.Validate(Map(request));
        return Ok(new { result.IsValid, result.Errors });
    }

    private static AccessPolicy Map(AccessPolicyUpsertRequest request) => new()
    {
        Resource = request.Resource.Trim(),
        Action = request.Action.Trim(),
        Effect = request.Effect,
        SubjectType = request.SubjectType,
        SubjectKey = request.SubjectKey.Trim(),
        Condition = request.Condition is { } condition ? JsonDocument.Parse(condition.GetRawText()) : null,
        Priority = request.Priority,
        IsEnabled = request.IsEnabled,
        Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim()
    };
}
