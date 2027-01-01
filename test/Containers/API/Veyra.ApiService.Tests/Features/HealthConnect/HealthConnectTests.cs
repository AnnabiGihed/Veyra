namespace Veyra.ApiService.Tests.Features.HealthConnect;

using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Features.Health;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.HealthConnect;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies imports from Health Connect against the real database.
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class HealthConnectTests(PostgresServer server)
{
	#region Import Tests
	/// <summary>
	/// Verifies the needed feature, refusal for switched off features and that a repeat changes nothing.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Import_Repeated_IsStoredOnce()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		var day = HealthApi.Date(-1);
		var batch = new
		{
			weights = new[] { new { date = day, weightKg = 80, sourceId = "w-1" } },
			sleep = new[] { new { bedAtUtc = $"{HealthApi.Date(-2)}T22:00:00Z", wokeAtUtc = $"{day}T06:00:00Z", sourceId = "s-1" } },
			activities = new[] { new { kind = "Walk", minutes = 30, startedAtUtc = $"{day}T12:00:00Z", sourceId = "a-1" } },
			steps = new[] { new { date = day, steps = 4000, sourceId = "t-1" } },
		};
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Post, "health-connect/imports", batch);
		await client.SendAsync<JsonElement>(HttpMethod.Put, "privacy/consents/HealthConnectImport", new { textVersion = PrivacySettings.CurrentTextVersion });
		await client.EnableAsync("HealthConnect", "HealthProfile", "Activity");

		var first = await client.PostAsync<ImportTally>("health-connect/imports", batch);
		var again = await client.PostAsync<ImportTally>("health-connect/imports", batch);

		Assert.Equal(new ImportTally(3, 0, 1), first);
		Assert.Equal(new ImportTally(0, 3, 1), again);
	}

	/// <summary>
	/// Verifies the size limit of a batch.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Import_TooMany_Returns400()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.SendAsync<JsonElement>(HttpMethod.Put, "privacy/consents/HealthConnectImport", new { textVersion = PrivacySettings.CurrentTextVersion });
		await client.EnableAsync("HealthConnect");
		var steps = Enumerable.Range(0, 501).Select(index => new { date = HealthApi.Date(-index), steps = 1, sourceId = $"t-{index}" }).ToArray();

		await client.AssertFailsAsync(
			HttpStatusCode.BadRequest,
			null,
			HttpMethod.Post,
			"health-connect/imports",
			new { weights = Array.Empty<object>(), sleep = Array.Empty<object>(), activities = Array.Empty<object>(), steps });
	}
	#endregion
}
