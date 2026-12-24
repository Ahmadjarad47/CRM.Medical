using CRM.Medical.Application.Features.Accounting.Services;
using CRM.Medical.Application.Features.Insurance.Services;
using CRM.Medical.Application.Features.ServiceRequests.Services;
using CRM.Medical.Application.Features.SpecialAccounts.Services;
using CRM.Medical.Infrastructure.Accounting;
using CRM.Medical.Infrastructure.Insurance;
using CRM.Medical.Infrastructure.ServiceRequests;
using CRM.Medical.Infrastructure.SpecialAccounts;
using Microsoft.Extensions.DependencyInjection;

namespace CRM.Medical.Infrastructure.Registration;

/// <summary>Accounting, special accounts, insurance approvals and the public request forms.</summary>
internal static class BusinessRequestsRegistration
{
    public static IServiceCollection AddBusinessRequests(this IServiceCollection services)
    {
        services.AddScoped<AccountingSettingsProvider>();
        services.AddScoped<IAccountingSettingsService, AccountingSettingsService>();
        services.AddScoped<ILabAccountStatementService, LabAccountStatementService>();
        services.AddScoped<ILabAccountPaymentService, LabAccountPaymentService>();

        services.AddScoped<InsuranceSubmissionValidator>();
        services.AddScoped<InsuranceApprovalNotifier>();
        services.AddScoped<IInsuranceApprovalRequestService, InsuranceApprovalRequestService>();

        services.AddScoped<IServiceRequestPageSettingsService, ServiceRequestPageSettingsService>();
        services.AddScoped<IVacantJobsService, VacantJobsService>();
        services.AddScoped<IEmploymentApplicationService, EmploymentApplicationService>();
        services.AddScoped<IClientJoinRequestService, ClientJoinRequestService>();
        services.AddScoped<IContractServiceRequestService, ContractServiceRequestService>();

        services.AddScoped<ISpecialTransactionService, SpecialTransactionService>();
        services.AddScoped<ISpecialTaskService, SpecialTaskService>();

        return services;
    }
}
