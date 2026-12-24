using CRM.Medical.API.Contracts.Special;
using CRM.Medical.API.Extensions;
using CRM.Medical.Application.Features.SpecialAccounts;
using CRM.Medical.Application.Features.SpecialAccounts.DTOs;
using CRM.Medical.Application.Features.SpecialAccounts.Services;
using Microsoft.AspNetCore.Authorization;

namespace CRM.Medical.API.Controllers.Special;

[ApiController]
[Authorize(Roles = "Special,Admin")]
[Route("api/special")]
[Tags("SpecialAccounts")]
public sealed class SpecialTransactionsController(ISpecialTransactionService transactions) : ControllerBase
{
    [HttpGet("payments")]
    public async Task<IActionResult> ListPayments([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct) =>
        Ok(await transactions.ListPaymentsAsync(User.GetRequiredUserId(), from, to, ct));

    [HttpPost("payments")]
    public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentRequest request, CancellationToken ct)
    {
        var input = new SaveSpecialTransactionInput(request.Date, request.Amount, request.Description, request.Note);
        var payment = await transactions.CreatePaymentAsync(User.GetRequiredUserId(), input, ct);
        return Created($"/api/special/payments/{payment.Id}", payment);
    }

    [HttpGet("expenses")]
    public async Task<IActionResult> ListExpenses([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct) =>
        Ok(await transactions.ListExpensesAsync(User.GetRequiredUserId(), from, to, ct));

    [HttpPost("expenses")]
    public async Task<IActionResult> CreateExpense([FromBody] CreateExpenseRequest request, CancellationToken ct)
    {
        var input = new SaveSpecialTransactionInput(request.Date, request.Amount, request.ExpenseType, request.Note);
        var expense = await transactions.CreateExpenseAsync(User.GetRequiredUserId(), input, ct);
        return Created($"/api/special/expenses/{expense.Id}", expense);
    }

    [HttpGet("statement")]
    public async Task<IActionResult> Statement([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct) =>
        Ok(await transactions.GetStatementAsync(User.GetRequiredUserId(), from, to, ct));

    [HttpGet("lookup/descriptions")]
    public IActionResult Descriptions() => Ok(new { items = SpecialAccountLookups.PaymentDescriptions });

    [HttpGet("lookup/expense-types")]
    public IActionResult ExpenseTypes() => Ok(new { items = SpecialAccountLookups.ExpenseTypes });
}
