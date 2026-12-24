using CRM.Medical.Application.Features.Ads;
using CRM.Medical.Application.Features.Banners;
using CRM.Medical.Application.Features.Complaints;
using CRM.Medical.Application.Features.Dashboard.Queries.GetDashboard;
using CRM.Medical.Application.Features.Pages;
using CRM.Medical.Application.Features.SlideCards;
using CRM.Medical.Application.Features.SubscriptionPackages;
using CRM.Medical.Application.Features.Templates;
using CRM.Medical.Application.Features.WelcomePages;
using CRM.Medical.Infrastructure.Dashboard;
using CRM.Medical.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace CRM.Medical.Infrastructure.Registration;

/// <summary>Website content, complaints and the dashboard.</summary>
internal static class ContentRegistration
{
    public static IServiceCollection AddContent(this IServiceCollection services)
    {
        services.AddScoped<IComplaintRepository, ComplaintRepository>();
        services.AddScoped<ISubscriptionPackageRepository, SubscriptionPackageRepository>();
        services.AddScoped<ISlideCardRepository, SlideCardRepository>();
        services.AddScoped<IBannerRepository, BannerRepository>();
        services.AddScoped<IAdRepository, AdRepository>();
        services.AddScoped<IWelcomePageRepository, WelcomePageRepository>();
        services.AddScoped<IPageRepository, PageRepository>();
        services.AddScoped<ITemplateRepository, TemplateRepository>();
        services.AddScoped<DashboardChartBuilder>();
        services.AddScoped<IDashboardReadService, DashboardReadService>();

        return services;
    }
}
