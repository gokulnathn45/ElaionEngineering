using ElaionEngineering.Application.Interfaces;
using ElaionEngineering.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ElaionEngineering.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<ICompanyService, CompanyService>();
        services.AddSingleton<IServiceCatalogService, ServiceCatalogService>();
        services.AddScoped<IContactEnquiryService, ContactEnquiryService>();

        return services;
    }
}
