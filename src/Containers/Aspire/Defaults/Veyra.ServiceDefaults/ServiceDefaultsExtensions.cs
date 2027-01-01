namespace Veyra.ServiceDefaults;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Pivot.Framework.Containers.API.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Applies shared telemetry, health, and HTTP client defaults to server hosts.
/// </summary>
public static class ServiceDefaultsExtensions
{
	#region Constants
	/// <summary>
	/// The health route that the Aspire probes use in Development.
	/// </summary>
	public const string HealthPath = "/health";
	#endregion

	#region Public Methods
	/// <summary>
	/// Registers the common server services used in local orchestration.
	/// </summary>
	/// <param name="builder">The host builder receiving the defaults.</param>
	/// <returns>The same builder for further host configuration.</returns>
	/// <exception cref="ArgumentNullException"><paramref name="builder"/> is null.</exception>
	public static IHostApplicationBuilder AddServiceDefaults(this IHostApplicationBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);

		builder.Services.AddHealthChecks();
		builder.Services.AddServiceDiscovery();
		builder.Services.ConfigureHttpClientDefaults(client =>
		{
			client.AddStandardResilienceHandler();
			client.AddServiceDiscovery();
		});

		var telemetry = builder.Services.AddOpenTelemetry()
			.WithMetrics(metrics => metrics
				.AddAspNetCoreInstrumentation()
				.AddHttpClientInstrumentation()
				.AddRuntimeInstrumentation())
			.WithTracing(tracing => tracing
				.AddAspNetCoreInstrumentation()
				.AddHttpClientInstrumentation());

		if (!string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]))
		{
			telemetry.UseOtlpExporter();
		}

		return builder;
	}

	/// <summary>
	/// Maps the probes: liveness without any dependency and readiness with the dependencies, in every environment, and in
	/// Development also <see cref="HealthPath"/> with every check for Aspire. All are anonymous; readiness stays subject to the
	/// rate limit of the host.
	/// </summary>
	/// <param name="endpoints">The routes of the application.</param>
	/// <returns>The same routes.</returns>
	/// <exception cref="ArgumentNullException"><paramref name="endpoints"/> is null.</exception>
	public static IEndpointRouteBuilder MapVeyraHealthChecks(this IEndpointRouteBuilder endpoints)
	{
		ArgumentNullException.ThrowIfNull(endpoints);
		if (endpoints.ServiceProvider.GetRequiredService<IHostEnvironment>().IsDevelopment())
		{
			// It runs every check without a limit, so no published host may offer it.
			endpoints.MapHealthChecks(HealthPath).AllowAnonymous().DisableRateLimiting();
		}

		endpoints.MapPivotLiveness().AllowAnonymous().DisableRateLimiting();

		// Readiness reaches the dependencies and is open to the internet, so the general limit of the host applies.
		endpoints.MapPivotReadiness().AllowAnonymous();
		return endpoints;
	}
	#endregion
}
