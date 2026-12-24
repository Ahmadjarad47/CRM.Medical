using CRM.Medical.Application.Features.Insurance.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CRM.Medical.Application.Features.Insurance.CQRS;

public sealed record SubmitInsuranceApprovalRequestCommand(string PatientId, int? InsuranceCompanyId, string InsuredName, string InsuranceNumber, string MobileNumber, IFormFile InsuranceCardImage, IFormFile PrescriptionImage) : IRequest<InsuranceApprovalSubmissionResponseDto>;
