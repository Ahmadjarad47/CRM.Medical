using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CRM.Medical.Application.Features.ServiceRequests.CQRS;

public sealed record SubmitEmploymentApplicationCommand(string FullName, string ResidencePlace, string MobileNumber, string Email, string AcademicDegree, string PreviousExperience, int YearsOfExperience, string Skills, string? AdditionalCertificates, int VacantJobId, IFormFile CvFile) : IRequest<ServiceRequestSubmissionResponseDto>;
