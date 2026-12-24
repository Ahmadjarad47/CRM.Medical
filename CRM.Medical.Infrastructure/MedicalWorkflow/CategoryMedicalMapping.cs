using CRM.Medical.Application.Features.CategoryMedical.DTOs;
using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

internal static class CategoryMedicalMapping
{
    public static CategoryMedicalDto Map(CategoryMedical e) =>
        new(
            e.Id,
            e.NameAr,
            e.NameEn,
            e.Description,
            e.ImageUrl,
            e.DisplayOrder,
            e.IsActive,
            e.CreatedAt,
            e.UpdatedAt);
}
