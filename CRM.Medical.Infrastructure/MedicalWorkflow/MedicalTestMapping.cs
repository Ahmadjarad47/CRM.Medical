using CRM.Medical.Application.Features.MedicalTests.DTOs;
using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

internal static class MedicalTestMapping
{
    public static MedicalTestDto Map(MedicalTest e) =>
        new(
            e.Id,
            e.NameAr,
            e.NameEn,
            e.Price,
            e.CategoryMedicalId,
            e.CategoryMedical.NameAr,
            e.CategoryMedical.NameEn,
            e.SampleType,
            MedicalWorkflowJson.ToJsonElement(e.ParameterSchema),
            e.Status,
            e.CreatedAt,
            e.UpdatedAt);
}
