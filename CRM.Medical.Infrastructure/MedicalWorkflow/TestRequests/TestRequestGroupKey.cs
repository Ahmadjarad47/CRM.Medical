namespace CRM.Medical.Infrastructure.MedicalWorkflow;

/// <summary>Rows created together in one request share all of these values.</summary>
internal sealed record TestRequestGroupKey(
    DateTime CreatedAt,
    string? CreatedByUserId,
    DateTime RequestDate,
    string Status,
    double TotalAmount,
    string? Notes,
    string? DoctorId,
    string? LabClientId,
    string? DirectPatientId,
    int? ExternalPatientId,
    string? MetadataJson);
