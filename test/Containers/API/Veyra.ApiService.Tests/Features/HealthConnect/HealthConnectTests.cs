namespace Veyra.ApiService.Tests.Features.HealthConnect;

using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Features.Health;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Activity;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.HealthConnect;
using Veyra.Application.Features.Hydration;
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
	/// Verifies that a workout the person logged and a watch recorded counts once for the day and the water target, while both
	/// records stay stored. The second case starts on the watch before midnight and in the app after it.
	/// </summary>
	/// <param name="loggedTime">The time the logged workout starts.</param>
	/// <param name="watchDay">The day the watch starts, relative to today.</param>
	/// <param name="watchTime">The time the watch starts.</param>
	/// <returns>A task that completes when the test finished.</returns>
	[Theory]
	[InlineData("12:00", -1, "11:58")]
	[InlineData("00:02", -2, "23:59")]
	public async Task Import_WorkoutAlreadyLogged_CountsOnce(string loggedTime, int watchDay, string watchTime)
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);
		using var changed = await client.SendAsync(HttpMethod.Put, "account/preferences", new { language = "English", timeZoneId = "Etc/UTC" });
		Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
		await client.SendAsync<JsonElement>(HttpMethod.Put, "privacy/consents/HealthConnectImport", new { textVersion = PrivacySettings.CurrentTextVersion });
		await client.EnableAsync("HealthConnect", "Activity", "Hydration");
		var proposal = await client.PostAsync<TargetProposalView>("health/targets/proposals", body: null);
		await client.PostAsync<TargetView>($"health/targets/proposals/{proposal.Target?.Id}/confirm", body: null);
		var day = HealthApi.Date(-1);
		var resting = await client.GetAsync<HydrationDayView>($"hydration/days/{day}");
		var logged = await client.PostAsync<SessionView>("activity/sessions", new
		{
			kind = "Strength",
			minutes = 30,
			startedAtUtc = $"{day}T{loggedTime}:00Z",
			source = "Manual",
			operationId = Guid.CreateVersion7(),
			recordedAtUtc = DateTimeOffset.UtcNow,
		});
		var before = await client.GetAsync<HydrationDayView>($"hydration/days/{day}");

		var tally = await client.PostAsync<ImportTally>("health-connect/imports", new
		{
			weights = Array.Empty<object>(),
			sleep = Array.Empty<object>(),
			activities = new[] { new { kind = "Other", minutes = 35, startedAtUtc = $"{HealthApi.Date(watchDay)}T{watchTime}:00Z", sourceId = "watch-1" } },
			steps = Array.Empty<object>(),
		});

		Assert.Equal(1, tally.Imported);
		var view = await client.GetAsync<ActivityDayView>($"activity/days/{day}");
		Assert.Equal(logged.Id, Assert.Single(view.Done).Id);
		var after = await client.GetAsync<HydrationDayView>($"hydration/days/{day}");
		Assert.True(before.Target.TargetMl > resting.Target.TargetMl);
		Assert.Equal(before.Target.TargetMl, after.Target.TargetMl);
		Assert.Equal(2, (await client.GetAsync<IReadOnlyList<SessionView>>($"activity/sessions?from={HealthApi.Date(-2)}&to={day}")).Count);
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
