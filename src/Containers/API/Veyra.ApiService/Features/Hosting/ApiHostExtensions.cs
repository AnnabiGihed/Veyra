namespace Veyra.ApiService.Features.Hosting;

using System.Text.Json.Serialization;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Pivot.Framework.Containers.API.Health;
using Pivot.Framework.Containers.API.Middleware;
using Pivot.Framework.Containers.API.Versioning;
using Pivot.Framework.Containers.AspNetCore.ReverseProxy;
using Scalar.AspNetCore;
using Veyra.ApiService.Features.Authentication;
using Veyra.ApiService.Features.Catalog;
using Veyra.ApiService.Features.Health;
using Veyra.ApiService.Features.OpenApi;
using Veyra.Application;
using Veyra.Application.Features.Health;
using Veyra.Infrastructure;
using Veyra.Persistence.EntityFrameworkCore;
using Veyra.ServiceDefaults;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Composes the API host: its services and its request pipeline. No transaction middleware runs, because the
///               unit of work is the only owner of a transaction (ADR-0017).
/// </summary>
public static class ApiHostExtensions
{
	#region Constants
	/// <summary>
	/// The connection string of the Veyra database.
	/// </summary>
	public const string ConnectionStringName = "Veyra";

	/// <summary>
	/// How long readiness waits for the database, so that a silent network gives an answer instead of a hanging probe.
	/// </summary>
	private static readonly TimeSpan DatabaseCheckTimeout = TimeSpan.FromSeconds(5);
	#endregion

	#region Public Methods
	/// <summary>
	/// Registers the services of the API.
	/// </summary>
	/// <param name="builder">The host builder.</param>
	/// <returns>The same builder.</returns>
	/// <exception cref="InvalidOperationException">The database connection string is missing.</exception>
	public static WebApplicationBuilder AddVeyraApi(this WebApplicationBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);
		var connectionString = builder.Configuration.GetConnectionString(ConnectionStringName)
			?? throw new InvalidOperationException($"ConnectionStrings:{ConnectionStringName} is required.");
		builder.AddServiceDefaults();
		builder.Services.AddHealthChecks().Add(new HealthCheckRegistration(
			"postgresql",
			_ => new DatabaseHealthCheck(connectionString),
			HealthStatus.Unhealthy,
			[HealthEndpointDefaults.ReadinessTag],
			DatabaseCheckTimeout));
		builder.AddVeyraReverseProxyTrust();
		builder.Services.AddVeyraApplication();
		builder.Services.AddVeyraPersistence(connectionString);
		builder.Services.AddVeyraInfrastructure();

		// The migration runs first, so the seeding finds its tables.
		if (builder.Environment.IsDevelopment() && builder.Configuration.GetValue<bool>(DatabaseMigrationService.SettingName))
		{
			builder.Services.AddHostedService<DatabaseMigrationService>();
		}

		if (builder.Configuration.GetValue<bool>(CatalogSeedingService.SettingName))
		{
			builder.Services.AddHostedService<CatalogSeedingService>();
		}

		builder.Services.AddSingleton<IValidateOptions<HealthPolicyOptions>, HealthPolicyOptionsValidator>();
		builder.Services.AddOptions<HealthPolicyOptions>().BindConfiguration(HealthPolicyOptions.SectionName).ValidateOnStart();
		builder.Services.AddVeyraAuthentication(builder.Configuration);
		builder.Services.AddVeyraRateLimits(builder.Configuration);
		builder.Services.AddProblemDetails();
		builder.Services.AddPivotApiVersioning();

		// Names only: a number would let a caller store a value that no member has.
		builder.Services.AddControllers().AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false)));

		// The OpenAPI generator reads these options, so enums appear as names in the contract as they do on the wire.
		builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false)));
		builder.Services.AddVeyraOpenApi();
		return builder;
	}

	/// <summary>
	/// Builds the request pipeline.
	/// </summary>
	/// <param name="app">The application.</param>
	/// <returns>The same application.</returns>
	public static WebApplication UseVeyraApi(this WebApplication app)
	{
		ArgumentNullException.ThrowIfNull(app);
		app.UseMiddleware<ExceptionHandlerMiddleware>(new ErrorDetailEnvironment(app.Environment));
		app.UsePivotReverseProxyTrust();
		app.UseStatusCodePages();
		app.UseRouting();
		app.UseAuthentication();
		app.UseRateLimiter();
		app.UseAuthorization();
		app.MapVeyraHealthChecks();
		app.MapControllers();
		if (app.Environment.IsDevelopment())
		{
			// The contract and its viewer help to build the clients; a published host shows neither.
			app.MapOpenApi().AllowAnonymous();
			app.MapScalarApiReference().AllowAnonymous();
		}

		// Without this endpoint the fallback policy would answer 401 for a path that does not exist. The default pattern
		// leaves out paths that look like files, such as the contract that is not served here.
		app.MapFallback("{*path}", () => TypedResults.NotFound()).AllowAnonymous().ExcludeFromDescription();
		return app;
	}
	#endregion
}
