namespace Veyra.Infrastructure;

using Microsoft.Extensions.DependencyInjection;
using Veyra.Application.Features.Activity;
using Veyra.Application.Features.Catalog.Lookup;
using Veyra.Application.Features.Catalog.Seed;
using Veyra.Application.Features.Notifications;
using Veyra.Application.Features.Retail.Imports;
using Veyra.Infrastructure.Features.Activity;
using Veyra.Infrastructure.Features.Catalog;
using Veyra.Infrastructure.Features.Push;
using Veyra.Infrastructure.Features.Retail;
using Veyra.Infrastructure.Features.Weather;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Registers the adapters to outside services.
/// </summary>
public static class InfrastructureServiceCollectionExtensions
{
	#region Public Methods
	/// <summary>
	/// Adds the adapters.
	/// </summary>
	/// <param name="services">The services.</param>
	/// <returns>The same services.</returns>
	public static IServiceCollection AddVeyraInfrastructure(this IServiceCollection services)
	{
		ArgumentNullException.ThrowIfNull(services);
		services.AddSingleton<IWeatherForecast, UnavailableWeatherForecast>();
		services.AddSingleton<IExerciseCatalog, EmbeddedExerciseCatalog>();
		services.AddSingleton<ICatalogSampleSource, EmbeddedCatalogSampleSource>();
		services.AddOptions<PushOptions>().BindConfiguration(PushOptions.SectionName);
		services.AddSingleton<IPushSender, UnconfiguredPushSender>();
		services.AddOptions<OpenPricesOptions>().BindConfiguration(OpenPricesOptions.SectionName);
		services.AddOptions<OpenFoodFactsOptions>().BindConfiguration(OpenFoodFactsOptions.SectionName);
		services.AddHttpClient<OpenPricesSource>();
		services.AddTransient<IPriceSource>(provider => provider.GetRequiredService<OpenPricesSource>());

		// The request path holds the barcode, so the default request logging is switched off.
		services.AddHttpClient<IFoodLookup, OpenFoodFactsLookup>(client => client.MaxResponseContentBufferSize = OpenFoodFactsLookup.MaximumResponseBytes)
			.RemoveAllLoggers();
		return services;
	}
	#endregion
}
