using CRM.Medical.Application.Features.TestRequests.DTOs;
using CRM.Medical.Domain.Entities;

namespace CRM.Medical.Infrastructure.MedicalWorkflow;

internal static class TestRequestMapping
{
    public static GroupedTestRequestDto MapGroup(
        IEnumerable<TestRequest> requests,
        IReadOnlyDictionary<string, string> userNames)
    {
        var requestList = requests
            .OrderBy(request => request.Id)
            .ToList();

        var primaryRequest = requestList[0];
        var tests = requestList
            .Select(request => new TestRequestMedicalTestItemDto(
                request.Id,
                request.MedicalTestId,
                request.MedicalTest?.NameEn,
                MedicalWorkflowJson.ToJsonElement(request.MedicalTest?.ParameterSchema),
                TestRequestParameterBuilder.BuildParameterItems(request.MedicalTest?.ParameterSchema, request.Metadata)))
            .ToList();

        return new(
            primaryRequest.Id,
            tests.Select(test => test.TestRequestId).ToList(),
            tests,
            primaryRequest.DoctorId,
            ResolveUserName(userNames, primaryRequest.DoctorId),
            primaryRequest.LabClientId,
            ResolveUserName(userNames, primaryRequest.LabClientId),
            primaryRequest.DirectPatientId,
            ResolvePatientName(primaryRequest, userNames),
            primaryRequest.ExternalPatientId,
            primaryRequest.ExternalPatient?.FullName,
            primaryRequest.RequestDate,
            primaryRequest.Status,
            primaryRequest.TotalAmount,
            primaryRequest.Notes,
            MedicalWorkflowJson.ToJsonElement(primaryRequest.Metadata),
            primaryRequest.CreatedAt,
            requestList
                .Where(request => request.UpdatedAt.HasValue)
                .Select(request => request.UpdatedAt)
                .Max());
    }

    public static TestRequestGroupKey BuildGroupKey(TestRequest request) =>
        new(
            request.CreatedAt,
            request.CreatedByUserId,
            request.RequestDate,
            request.Status,
            request.TotalAmount,
            request.Notes,
            request.DoctorId,
            request.LabClientId,
            request.DirectPatientId,
            request.ExternalPatientId,
            request.Metadata?.RootElement.GetRawText());

    private static string? ResolveUserName(IReadOnlyDictionary<string, string> userNames, string? userId) =>
        !string.IsNullOrWhiteSpace(userId) && userNames.TryGetValue(userId, out var fullName)
            ? fullName
            : null;

    private static string? ResolvePatientName(TestRequest request, IReadOnlyDictionary<string, string> userNames) =>
        ResolveUserName(userNames, request.DirectPatientId) ?? request.ExternalPatient?.FullName;
}
