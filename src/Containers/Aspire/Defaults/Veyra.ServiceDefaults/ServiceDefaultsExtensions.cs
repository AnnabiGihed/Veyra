namespace Veyra.ServiceDefaults;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Applies shared telemetry, health, and HTTP client defaults to server hosts.
/// </summary>
public static class ServiceDefaultsExtensions
{
	#region Constants
	/// <summary>
	/// The health route shared by the server hosts and Aspire probes.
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
	#endregion
}
