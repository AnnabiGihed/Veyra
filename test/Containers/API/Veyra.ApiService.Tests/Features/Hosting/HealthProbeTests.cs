namespace Veyra.ApiService.Tests.Features.Hosting;

using System.Net;
using Testcontainers.PostgreSql;
using Veyra.ApiService.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that a lost database makes the host not ready without making it look dead.
/// </summary>
public sealed class HealthProbeTests
{
	#region Constants
	/// <summary>
	/// The PostgreSQL image the probe test container runs.
	/// </summary>
	private const string Image = "postgres:17-alpine";
	#endregion

	#region Tests
	/// <summary>
	/// Verifies that readiness follows the database and liveness does not.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Probes_DatabaseStops_ReadinessFailsAndLivenessHolds()
	{
		await using var container = new PostgreSqlBuilder(Image).Build();
		await container.StartAsync();

		// A Production host reads nothing from the database at start, so an empty one will do.
		await using var api = ProductionHost.Create(container.GetConnectionString());
		using var client = api.CreateClient();
		Assert.Equal(HttpStatusCode.OK, await StatusAsync(client, "/health/ready"));

		await container.StopAsync();

		Assert.Equal(HttpStatusCode.ServiceUnavailable, await StatusAsync(client, "/health/ready"));
		Assert.Equal(HttpStatusCode.NotFound, await StatusAsync(client, "/health"));
		Assert.Equal(HttpStatusCode.OK, await StatusAsync(client, "/health/live"));
	}

	/// <summary>
	/// Verifies that the probe that runs every check without a limit exists in Development only.
	/// </summary>
	/// <param name="environment">The environment.</param>
	/// <param name="expected">The status of the probe.</param>
	/// <returns>A task that completes with the check.</returns>
	[Theory]
	[InlineData("Development", HttpStatusCode.OK)]
	[InlineData("Staging", HttpStatusCode.NotFound)]
	[InlineData("Production", HttpStatusCode.NotFound)]
	public async Task Get_Health_ExistsInDevelopmentOnly(string environment, HttpStatusCode expected)
	{
		await using var container = new PostgreSqlBuilder(Image).Build();
		await container.StartAsync();
		var settings = ProductionHost.Settings();
		settings["RateLimits:GeneralPermits"] = "1";
		await using var api = new ApiFactory(container.GetConnectionString(), settings, environment: environment);
		using var client = api.CreateClient();

		Assert.Equal(expected, await StatusAsync(client, "/health"));
		Assert.Equal(HttpStatusCode.OK, await StatusAsync(client, "/health/live"));
	}

	/// <summary>
	/// Verifies that readiness is under the general limit and liveness is not.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Probes_OverTheLimit_OnlyReadinessIsLimited()
	{
		await using var container = new PostgreSqlBuilder(Image).Build();
		await container.StartAsync();
		var settings = ProductionHost.Settings();
		settings["RateLimits:GeneralPermits"] = "1";
		await using var api = ProductionHost.Create(container.GetConnectionString(), settings);
		using var client = api.CreateClient();

		Assert.Equal(HttpStatusCode.OK, await StatusAsync(client, "/health/ready"));
		Assert.Equal(HttpStatusCode.TooManyRequests, await StatusAsync(client, "/health/ready"));
		Assert.Equal(HttpStatusCode.OK, await StatusAsync(client, "/health/live"));
		Assert.Equal(HttpStatusCode.OK, await StatusAsync(client, "/health/live"));
	}
	#endregion

	#region Test Infrastructure
	/// <summary>
	/// Asks one probe.
	/// </summary>
	/// <param name="client">The client of the host.</param>
	/// <param name="path">The path of the probe.</param>
	/// <returns>The status of the answer.</returns>
	private static async Task<HttpStatusCode> StatusAsync(HttpClient client, string path)
	{
		using var response = await client.GetAsync(new Uri(path, UriKind.Relative)).ConfigureAwait(false);
		return response.StatusCode;
	}
	#endregion
}
