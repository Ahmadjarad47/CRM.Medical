using CRM.Medical.API.Contracts.Special;
using CRM.Medical.API.Extensions;
using CRM.Medical.Application.Features.SpecialAccounts.DTOs;
using CRM.Medical.Application.Features.SpecialAccounts.Services;
using Microsoft.AspNetCore.Authorization;

namespace CRM.Medical.API.Controllers.Special;

[ApiController]
[Authorize(Roles = "Special,Admin")]
[Route("api/special")]
[Tags("SpecialAccounts")]
public sealed class SpecialTasksController(ISpecialTaskService tasks) : ControllerBase
{
    [HttpGet("tasks")]
    public async Task<IActionResult> ListTasks(CancellationToken ct) =>
        Ok(await tasks.ListAsync(User.GetRequiredUserId(), ct));

    [HttpPost("tasks")]
    public async Task<IActionResult> CreateTask([FromBody] SaveTaskRequest request, CancellationToken ct)
    {
        var input = new CreateSpecialTaskInput(
            request.Title, request.Description, request.DueDate, request.DueTime, request.ReminderEnabled);
        var task = await tasks.CreateAsync(User.GetRequiredUserId(), input, ct);
        return Created($"/api/special/tasks/{task.Id}", task);
    }

    [HttpPatch("tasks/{id}")]
    public async Task<IActionResult> UpdateTask(string id, [FromBody] PatchTaskRequest request, CancellationToken ct)
    {
        var input = new PatchSpecialTaskInput(
            request.Title,
            request.Description,
            request.DueDate,
            request.DueTime,
            request.DueTimeSpecified,
            request.ReminderEnabled,
            request.Completed);
        return Ok(await tasks.UpdateAsync(User.GetRequiredUserId(), id, input, ct));
    }

    [HttpDelete("tasks/{id}")]
    public async Task<IActionResult> DeleteTask(string id, CancellationToken ct)
    {
        await tasks.DeleteAsync(User.GetRequiredUserId(), id, ct);
        return NoContent();
    }
}
