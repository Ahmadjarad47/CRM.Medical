using CRM.Medical.Application.Features.Insurance.DTOs;
using CRM.Medical.Domain.Entities.Insurance;

namespace CRM.Medical.Infrastructure.Insurance;

internal static class InsuranceApprovalMapping
{
    public static InsuranceApprovalRequestDto MapSummary(InsuranceApprovalRequest request) =>
        new(
            request.Id,
            request.PatientId,
            request.Patient.FullName,
            request.InsuranceCompanyId,
            request.InsuranceCompany?.Name,
            request.InsuredName,
            request.InsuranceNumber,
            request.MobileNumber,
            request.Status,
            request.Notes,
            request.RejectionReason,
            request.CreatedAt,
            request.UpdatedAt);

    public static InsuranceApprovalRequestDetailsDto MapDetails(InsuranceApprovalRequest request) =>
        new(
            request.Id,
            request.PatientId,
            request.Patient.FullName,
            request.InsuranceCompanyId,
            request.InsuranceCompany?.Name,
            request.InsuredName,
            request.InsuranceNumber,
            request.MobileNumber,
            request.InsuranceCardImageUrl,
            request.InsuranceCardOriginalFileName,
            request.PrescriptionImageUrl,
            request.PrescriptionOriginalFileName,
            request.Status,
            request.Notes,
            request.RejectionReason,
            request.CreatedAt,
            request.UpdatedAt);
}
