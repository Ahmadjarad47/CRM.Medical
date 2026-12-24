using CRM.Medical.Application.Features.Appointments.Services;
using CRM.Medical.Application.Features.Availabilities.Services;
using CRM.Medical.Application.Features.CategoryMedical.Services;
using CRM.Medical.Application.Features.ExternalPatients.Services;
using CRM.Medical.Application.Features.MedicalTests.Services;
using CRM.Medical.Application.Features.TestRequests.Services;
using CRM.Medical.Application.Features.TestResults.Services;
using CRM.Medical.Infrastructure.MedicalWorkflow;
using Microsoft.Extensions.DependencyInjection;

namespace CRM.Medical.Infrastructure.Registration;

/// <summary>Tests, requests, results, patients and appointments.</summary>
internal static class MedicalWorkflowRegistration
{
    public static IServiceCollection AddMedicalWorkflow(this IServiceCollection services)
    {
        services.AddScoped<IMedicalTestService, MedicalTestService>();
        services.AddScoped<ICategoryMedicalService, CategoryMedicalService>();
        services.AddScoped<ITestRequestService, TestRequestService>();
        services.AddScoped<IExternalPatientService, ExternalPatientService>();
        services.AddScoped<ITestResultService, TestResultService>();
        services.AddScoped<IAvailabilityService, AvailabilityService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<WorkflowPatientResolver>();
        services.AddScoped<TestRequestReader>();
        services.AddScoped<TestRequestPatientValidator>();
        services.AddScoped<TestRequestNotifier>();
        services.AddScoped<TestResultReader>();
        services.AddScoped<TestResultNotifier>();
        services.AddScoped<AppointmentReader>();
        services.AddScoped<AppointmentAccess>();
        services.AddScoped<AppointmentBookingValidator>();
        services.AddScoped<IAppointmentSlotService, AppointmentSlotService>();

        return services;
    }
}
