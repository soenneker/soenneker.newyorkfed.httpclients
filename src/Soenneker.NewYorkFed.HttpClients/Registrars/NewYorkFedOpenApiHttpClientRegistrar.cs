using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.NewYorkFed.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Registrar;

namespace Soenneker.NewYorkFed.HttpClients.Registrars;

/// <summary>
/// Registers the OpenAPI HttpClient wrapper for dependency injection.
/// </summary>
public static class NewYorkFedOpenApiHttpClientRegistrar
{
    /// <summary>
    /// Adds <see cref="NewYorkFedOpenApiHttpClient"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddNewYorkFedOpenApiHttpClientAsSingleton(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddSingleton<INewYorkFedOpenApiHttpClient, NewYorkFedOpenApiHttpClient>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="NewYorkFedOpenApiHttpClient"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddNewYorkFedOpenApiHttpClientAsScoped(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddScoped<INewYorkFedOpenApiHttpClient, NewYorkFedOpenApiHttpClient>();

        return services;
    }
}
