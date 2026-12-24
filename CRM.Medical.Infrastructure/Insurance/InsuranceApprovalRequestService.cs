using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Common.Responses;
using CRM.Medical.Application.Common.Storage;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Application.Features.Insurance.CQRS;
using CRM.Medical.Application.Features.Insurance.DTOs;
using CRM.Medical.Application.Features.Insurance.Services;
using CRM.Medical.Domain.Entities.Insurance;
using CRM.Medical.Domain.Enums;
using CRM.Medical.Infrastructure.Common;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CRM.Medical.Infrastructure.Insurance;

public sealed class InsuranceApprovalRequestService(
    MedicalDbContext db,
    IFileStorageService fileStorage,
    IAccessPolicyEvaluator accessPolicyEvaluator,
    InsuranceSubmissionValidator validator,
    InsuranceApprovalNotifier notifier) : IInsuranceApprovalRequestService
{
    private const string Resource = "insurance_approval_requests";
    private const string SuccessMessage =
        "تم استلام الطلب وسيتم إرسال إشعار إليك لتتبع حالة الطلب. شكراً لثقتك بمخبر المتوالي للتحاليل الطبية.";

    public async Task<InsuranceApprovalSubmissionResponseDto> SubmitAsync(
        SubmitInsuranceApprovalRequestCommand command,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAsync(command, cancellationToken);
        var request = new InsuranceApprovalRequest
        {
            PatientId = command.PatientId,
            InsuranceCompanyId = command.InsuranceCompanyId,
            InsuredName = InputGuard.Required(command.InsuredName, "Insured name"),
            InsuranceNumber = InputGuard.Required(command.InsuranceNumber, "Insurance number"),
            MobileNumber = InputGuard.Required(command.MobileNumber, "Mobile number"),
            InsuranceCardOriginalFileName = command.InsuranceCardImage.FileName,
            PrescriptionOriginalFileName = command.PrescriptionImage.FileName,
            Status = InsuranceApprovalRequestStatus.New
        };

        request.InsuranceCardImageUrl = await fileStorage.UploadImageAsync(command.InsuranceCardImage, cancellationToken);
        request.PrescriptionImageUrl = await fileStorage.UploadImageAsync(command.PrescriptionImage, cancellationToken);

        db.InsuranceApprovalRequests.Add(request);
        await db.SaveChangesAsync(cancellationToken);
        return new InsuranceApprovalSubmissionResponseDto(SuccessMessage);
    }

    public Task<PagedResult<InsuranceApprovalRequestDto>> ListMyAsync(
        string patientId,
        int page,
        int pageSize,
        CancellationToken cancellationToken) =>
        ToPageAsync(RequestsWithDetails().Where(r => r.PatientId == patientId), page, pageSize, cancellationToken);

    public async Task<InsuranceApprovalRequestDetailsDto> GetMyByIdAsync(
        string patientId,
        int id,
        CancellationToken cancellationToken)
    {
        var request = await RequestsWithDetails()
            .FirstOrDefaultAsync(r => r.Id == id && r.PatientId == patientId, cancellationToken)
            ?? throw NotFound(id);
        return InsuranceApprovalMapping.MapDetails(request);
    }

    public async Task<PagedResult<InsuranceApprovalRequestDto>> ListAsync(
        int page,
        int pageSize,
        InsuranceApprovalRequestStatus? status,
        string? search,
        CancellationToken cancellationToken)
    {
        var query = await accessPolicyEvaluator.ApplyAsync(RequestsWithDetails(), Resource, "read", cancellationToken);
        if (status is not null)
            query = query.Where(r => r.Status == status.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(r =>
                r.InsuredName.ToLower().Contains(term) ||
                r.InsuranceNumber.ToLower().Contains(term) ||
                r.MobileNumber.ToLower().Contains(term) ||
                r.Patient.FullName.ToLower().Contains(term));
        }

        return await ToPageAsync(query, page, pageSize, cancellationToken);
    }

    public async Task<InsuranceApprovalRequestDetailsDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var query = await accessPolicyEvaluator.ApplyAsync(RequestsWithDetails(), Resource, "read", cancellationToken);
        var request = await query.FirstOrDefaultAsync(r => r.Id == id, cancellationToken) ?? throw NotFound(id);
        return InsuranceApprovalMapping.MapDetails(request);
    }

    public async Task<InsuranceApprovalRequestDetailsDto> UpdateStatusAsync(
        int id,
        InsuranceApprovalRequestStatus status,
        string? notes,
        string? rejectionReason,
        CancellationToken cancellationToken)
    {
        var request = await FindForChangeAsync(id, "update", cancellationToken);
        request.Status = status;
        request.Notes = InputGuard.TrimToNull(notes);
        request.RejectionReason = status == InsuranceApprovalRequestStatus.Rejected
            ? InputGuard.TrimToNull(rejectionReason)
            : null;

        await db.SaveChangesAsync(cancellationToken);
        await notifier.NotifyStatusChangedAsync(request, cancellationToken);
        return InsuranceApprovalMapping.MapDetails(request);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        db.InsuranceApprovalRequests.Remove(await FindForChangeAsync(id, "delete", cancellationToken));
        await db.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<InsuranceApprovalRequest> RequestsWithDetails() =>
        db.InsuranceApprovalRequests.AsNoTracking().Include(r => r.Patient).Include(r => r.InsuranceCompany);

    private static Task<PagedResult<InsuranceApprovalRequestDto>> ToPageAsync(
        IQueryable<InsuranceApprovalRequest> query, int page, int pageSize, CancellationToken cancellationToken) =>
        query.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id)
            .ToPagedResultAsync(page, pageSize, InsuranceApprovalMapping.MapSummary, cancellationToken);

    private async Task<InsuranceApprovalRequest> FindForChangeAsync(int id, string action, CancellationToken cancellationToken)
    {
        var request = await db.InsuranceApprovalRequests.Include(r => r.Patient).Include(r => r.InsuranceCompany)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken) ?? throw NotFound(id);
        await accessPolicyEvaluator.RequireAccessAsync(
            request, Resource, action, "insurance approval request", cancellationToken);
        return request;
    }

    private static ApplicationNotFoundException NotFound(int id) => new($"Insurance approval request '{id}' was not found.");
}
