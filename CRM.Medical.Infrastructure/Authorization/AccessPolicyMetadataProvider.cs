using CRM.Medical.Application.Authorization;
using CRM.Medical.Application.Exceptions;
using CRM.Medical.Domain.Entities;
using CRM.Medical.Domain.Entities.Accounting;
using CRM.Medical.Domain.Entities.Insurance;
using CRM.Medical.Domain.Entities.ServiceRequests;
using CRM.Medical.Domain.Entities.Store;

namespace CRM.Medical.Infrastructure.Authorization;

internal sealed class AccessPolicyMetadataProvider : IAccessPolicyMetadataProvider
{
    private static readonly Dictionary<Type, string> Map = new()
    {
        [typeof(TestRequest)] = "test_requests",
        [typeof(TestResult)] = "test_results",
        [typeof(MedicalTest)] = "medical_tests",
        [typeof(CategoryMedical)] = "category_medical",
        [typeof(ExternalPatient)] = "external_patients",
        [typeof(SubscriptionPackage)] = "subscription_packages",
        [typeof(Conversation)] = "conversations",
        [typeof(ConversationParticipant)] = "conversation_participants",
        [typeof(Message)] = "messages",
        [typeof(User)] = "users",
        [typeof(Complaint)] = "complaints",
        [typeof(Banner)] = "banners",
        [typeof(Template)] = "templates",
        [typeof(ServiceRequestPageSetting)] = "service_request_page_settings",
        [typeof(VacantJob)] = "vacant_jobs",
        [typeof(EmploymentApplicationRequest)] = "employment_application_requests",
        [typeof(ClientJoinRequest)] = "client_join_requests",
        [typeof(ContractServiceRequest)] = "contract_service_requests",
        [typeof(InsuranceApprovalRequest)] = "insurance_approval_requests",
        [typeof(ProductCategory)] = "store_product_categories",
        [typeof(Product)] = "store_products",
        [typeof(StoreSetting)] = "store_settings",
        [typeof(StoreBanner)] = "store_banners",
        [typeof(StoreSlider)] = "store_sliders",
        [typeof(Coupon)] = "store_coupons",
        [typeof(StoreOrder)] = "store_orders",
        [typeof(AccountingPageSetting)] = "accounting_page_settings",
        [typeof(LabAccountPayment)] = "lab_account_payments",
        [typeof(LabAccountStatementFile)] = "lab_account_statement_files"
    };

    private static readonly Dictionary<string, Type> TypesByResource =
        Map.ToDictionary(pair => pair.Value, pair => pair.Key, StringComparer.Ordinal);

    public Type? ResolveEntityType(string resource) => TypesByResource.GetValueOrDefault(resource);

    public string ResolveResource<TEntity>() =>
        Map.TryGetValue(typeof(TEntity), out var resource)
            ? resource
            : throw new ApplicationBadRequestException($"No access-policy resource mapping exists for {typeof(TEntity).Name}.");
}
