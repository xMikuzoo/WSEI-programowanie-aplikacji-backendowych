using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AppCore;

public static class AppCoreModule
{
    public static IServiceCollection AddAppCoreModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddValidatorsFromAssemblyContaining<AppCoreModuleMarker>();
        services.AddFluentValidationAutoValidation();

        return services;
    }
}

internal sealed class AppCoreModuleMarker;
