using ElaionEngineering.Application.Interfaces;
using ElaionEngineering.Infrastructure.Configuration;
using ElaionEngineering.Infrastructure.Integrations.GoogleForms;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ElaionEngineering.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<GoogleFormsOptions>(configuration.GetSection(GoogleFormsOptions.SectionName));

        services.AddHttpClient<IGoogleFormsSubmissionService, GoogleFormsSubmissionService>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(15);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("ElaionEngineering-CorporatePlatform/1.0");
        });

        return services;
    }
}
