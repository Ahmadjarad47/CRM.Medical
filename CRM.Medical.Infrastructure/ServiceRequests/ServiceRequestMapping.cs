using CRM.Medical.Application.Features.ServiceRequests.DTOs;
using CRM.Medical.Domain.Entities.ServiceRequests;

namespace CRM.Medical.Infrastructure.ServiceRequests;

internal static class ServiceRequestMapping
{
    public static ServiceRequestPageSettingDto MapPageSetting(ServiceRequestPageSetting setting) =>
        new(
            setting.Id,
            setting.PageType,
            setting.AnnouncementTextAr,
            setting.AnnouncementTextEn,
            setting.TitleAr,
            setting.TitleEn,
            setting.DescriptionAr,
            setting.DescriptionEn,
            setting.IsActive,
            setting.CreatedAt,
            setting.UpdatedAt);

    public static VacantJobDto MapVacantJob(VacantJob job) =>
        new(
            job.Id,
            job.TitleAr,
            job.TitleEn,
            job.DescriptionAr,
            job.DescriptionEn,
            job.IsActive,
            job.SortOrder,
            job.CreatedAt,
            job.UpdatedAt);

    public static EmploymentApplicationRequestDto MapEmploymentApplication(EmploymentApplicationRequest request) =>
        new(
            request.Id,
            request.FullName,
            request.ResidencePlace,
            request.MobileNumber,
            request.Email,
            request.AcademicDegree,
            request.PreviousExperience,
            request.YearsOfExperience,
            request.Skills,
            request.AdditionalCertificates,
            request.VacantJobId,
            request.VacantJob.TitleAr,
            request.VacantJob.TitleEn,
            request.CvFileUrl,
            request.CvOriginalFileName,
            request.Status,
            request.Notes,
            request.CreatedAt,
            request.UpdatedAt);

    public static ClientJoinRequestDto MapClientJoinRequest(ClientJoinRequest request) =>
        new(
            request.Id,
            request.ManagerName,
            request.LabName,
            request.MobileNumber,
            request.Email,
            request.Address,
            request.AdditionalInfo,
            request.Status,
            request.Notes,
            request.CreatedAt,
            request.UpdatedAt);

    public static ContractServiceRequestDto MapContractServiceRequest(ContractServiceRequest request) =>
        new(
            request.Id,
            request.ContractType,
            request.ResponsibleName,
            request.OrganizationName,
            request.ExpectedSubscribersCount,
            request.ContactNumber,
            request.Email,
            request.Address,
            request.ContractDuration,
            request.AdditionalInfo,
            request.Status,
            request.Notes,
            request.CreatedAt,
            request.UpdatedAt);
}
