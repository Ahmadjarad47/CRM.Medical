using CRM.Medical.API.Extensions;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.API.Controllers.Special;

[ApiController]
[Authorize(Roles = "Special,Admin")]
[Route("api/special")]
public sealed class SpecialAccountsController(MedicalDbContext db) : ControllerBase
{
    [HttpGet("payments")]
    public async Task<IActionResult> ListPayments([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct) =>
        Ok((await TransactionQuery("payment", from, to).ToListAsync(ct)).Select(MapPayment));

    [HttpPost("payments")]
    public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentRequest request, CancellationToken ct)
    {
        ValidateAmount(request.Amount);
        var entity = new SpecialAccountTransaction
        {
            UserId = User.GetRequiredUserId(),
            Type = "payment",
            Date = request.Date,
            Amount = request.Amount,
            Category = Required(request.Description, "Description"),
            Note = request.Note?.Trim()
        };
        db.SpecialAccountTransactions.Add(entity);
        await db.SaveChangesAsync(ct);
        return Created($"/api/special/payments/pay-{entity.Id}", MapPayment(entity));
    }

    [HttpGet("expenses")]
    public async Task<IActionResult> ListExpenses([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct) =>
        Ok((await TransactionQuery("expense", from, to).ToListAsync(ct)).Select(MapExpense));

    [HttpPost("expenses")]
    public async Task<IActionResult> CreateExpense([FromBody] CreateExpenseRequest request, CancellationToken ct)
    {
        ValidateAmount(request.Amount);
        var entity = new SpecialAccountTransaction
        {
            UserId = User.GetRequiredUserId(),
            Type = "expense",
            Date = request.Date,
            Amount = request.Amount,
            Category = Required(request.ExpenseType, "ExpenseType"),
            Note = request.Note?.Trim()
        };
        db.SpecialAccountTransactions.Add(entity);
        await db.SaveChangesAsync(ct);
        return Created($"/api/special/expenses/exp-{entity.Id}", MapExpense(entity));
    }

    [HttpGet("statement")]
    public async Task<IActionResult> Statement([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct)
    {
        var rows = await TransactionQuery(null, from, to).ToListAsync(ct);
        var payments = rows.Where(x => x.Type == "payment").Select(MapPayment).ToList();
        var expenses = rows.Where(x => x.Type == "expense").Select(MapExpense).ToList();
        var totalPayments = payments.Sum(x => x.Amount);
        var totalExpenses = expenses.Sum(x => x.Amount);
        return Ok(new { payments, expenses, totalPayments, totalExpenses, balance = totalPayments - totalExpenses });
    }

    [HttpGet("tasks")]
    public async Task<IActionResult> ListTasks(CancellationToken ct)
    {
        var userId = User.GetRequiredUserId();
        var rows = await db.SpecialAccountTasks.AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.DueDate).ThenBy(x => x.DueTime)
            .ToListAsync(ct);
        return Ok(rows.Select(MapTask));
    }

    [HttpPost("tasks")]
    public async Task<IActionResult> CreateTask([FromBody] SaveTaskRequest request, CancellationToken ct)
    {
        var entity = new SpecialAccountTask
        {
            UserId = User.GetRequiredUserId(),
            Title = Required(request.Title, "Title"),
            Description = request.Description?.Trim(),
            DueDate = request.DueDate,
            DueTime = request.DueTime,
            ReminderEnabled = request.ReminderEnabled
        };
        db.SpecialAccountTasks.Add(entity);
        await db.SaveChangesAsync(ct);
        return Created($"/api/special/tasks/task-{entity.Id}", MapTask(entity));
    }

    [HttpPatch("tasks/{id}")]
    public async Task<IActionResult> UpdateTask(string id, [FromBody] PatchTaskRequest request, CancellationToken ct)
    {
        var entity = await FindTask(id, ct);
        var reminderScheduleChanged = request.DueDate.HasValue || request.DueTimeSpecified || request.ReminderEnabled.HasValue;
        if (request.Title is not null) entity.Title = Required(request.Title, "Title");
        if (request.Description is not null) entity.Description = request.Description.Trim();
        if (request.DueDate.HasValue) entity.DueDate = request.DueDate.Value;
        if (request.DueTimeSpecified) entity.DueTime = request.DueTime;
        if (request.ReminderEnabled.HasValue) entity.ReminderEnabled = request.ReminderEnabled.Value;
        if (request.Completed.HasValue) entity.Completed = request.Completed.Value;
        if (reminderScheduleChanged) entity.ReminderSent = false;
        await db.SaveChangesAsync(ct);
        return Ok(MapTask(entity));
    }

    [HttpDelete("tasks/{id}")]
    public async Task<IActionResult> DeleteTask(string id, CancellationToken ct)
    {
        db.SpecialAccountTasks.Remove(await FindTask(id, ct));
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpGet("lookup/descriptions")]
    public IActionResult Descriptions() => Ok(new { items = new[]
    {
        new LookupItem("consultation", "Consultation fees", "أتعاب استشارة"),
        new LookupItem("lab_share", "Laboratory share", "حصة مختبر"),
        new LookupItem("equipment", "Equipment rental", "إيجار معدات"),
        new LookupItem("other_income", "Other income", "دخل آخر")
    }});

    [HttpGet("lookup/expense-types")]
    public IActionResult ExpenseTypes() => Ok(new { items = new[]
    {
        new LookupItem("rent", "Rent", "إيجار"),
        new LookupItem("utilities", "Utilities", "مرافق"),
        new LookupItem("supplies", "Supplies", "مستلزمات"),
        new LookupItem("salary", "Salaries", "رواتب"),
        new LookupItem("other_exp", "Other expense", "مصروف آخر")
    }});

    private IQueryable<SpecialAccountTransaction> TransactionQuery(string? type, DateOnly? from, DateOnly? to)
    {
        var userId = User.GetRequiredUserId();
        var query = db.SpecialAccountTransactions.AsNoTracking().Where(x => x.UserId == userId);
        if (type is not null) query = query.Where(x => x.Type == type);
        if (from.HasValue) query = query.Where(x => x.Date >= from.Value);
        if (to.HasValue) query = query.Where(x => x.Date <= to.Value);
        return query.OrderByDescending(x => x.Date).ThenByDescending(x => x.Id);
    }

    private async Task<SpecialAccountTask> FindTask(string rawId, CancellationToken ct)
    {
        var normalized = rawId.StartsWith("task-", StringComparison.OrdinalIgnoreCase) ? rawId[5..] : rawId;
        if (!int.TryParse(normalized, out var id)) throw new ApplicationNotFoundException("Task not found.");
        var userId = User.GetRequiredUserId();
        return await db.SpecialAccountTasks.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, ct)
            ?? throw new ApplicationNotFoundException("Task not found.");
    }

    private static SpecialPaymentDto MapPayment(SpecialAccountTransaction x) =>
        new($"pay-{x.Id}", x.Date.ToString("yyyy-MM-dd"), x.Amount, x.Category, x.Note ?? string.Empty, x.CreatedAt);

    private static SpecialExpenseDto MapExpense(SpecialAccountTransaction x) =>
        new($"exp-{x.Id}", x.Date.ToString("yyyy-MM-dd"), x.Amount, x.Category, x.Note ?? string.Empty, x.CreatedAt);

    private static SpecialTaskDto MapTask(SpecialAccountTask x) =>
        new($"task-{x.Id}", x.Title, x.Description ?? string.Empty, x.DueDate.ToString("yyyy-MM-dd"), x.DueTime?.ToString("HH:mm") ?? string.Empty, x.ReminderEnabled, x.Completed, x.CreatedAt);

    private static string Required(string? value, string field) =>
        !string.IsNullOrWhiteSpace(value) ? value.Trim() : throw new ApplicationBadRequestException($"{field} is required.");

    private static void ValidateAmount(decimal amount)
    {
        if (amount <= 0) throw new ApplicationBadRequestException("Amount must be greater than zero.");
    }
}

public sealed record CreatePaymentRequest(DateOnly Date, decimal Amount, string Description, string? Note);
public sealed record CreateExpenseRequest(DateOnly Date, decimal Amount, string ExpenseType, string? Note);
public sealed record SaveTaskRequest(string Title, string? Description, DateOnly DueDate, TimeOnly? DueTime, bool ReminderEnabled);
public sealed record PatchTaskRequest(string? Title, string? Description, DateOnly? DueDate, TimeOnly? DueTime, bool DueTimeSpecified, bool? ReminderEnabled, bool? Completed);
public sealed record SpecialPaymentDto(string Id, string Date, decimal Amount, string Description, string Note, DateTime CreatedAt);
public sealed record SpecialExpenseDto(string Id, string Date, decimal Amount, string ExpenseType, string Note, DateTime CreatedAt);
public sealed record SpecialTaskDto(string Id, string Title, string Description, string DueDate, string DueTime, bool ReminderEnabled, bool Completed, DateTime CreatedAt);
public sealed record LookupItem(string Id, string LabelEn, string LabelAr);
