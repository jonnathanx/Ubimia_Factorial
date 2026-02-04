using FactorialCore.Services;
using FactorialCore.Strategies;
using FactorialCore.Validators;
using Microsoft.Extensions.DependencyInjection;

namespace FactorialCore.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFactorialServices(
        this IServiceCollection services)
    {
        services.AddSingleton<IInputValidator, FactorialInputValidator>();
        services.AddSingleton<IFactorialStrategy, IterativeFactorialStrategy>();

        services.AddSingleton<IFactorialService, FactorialService>();
        return services;
    }
}
