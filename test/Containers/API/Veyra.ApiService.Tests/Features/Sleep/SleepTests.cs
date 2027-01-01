namespace Veyra.ApiService.Tests.Features.Sleep;

using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Features.Scheduling;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the sleep profile and logs against the real database.
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class SleepTests(PostgresServer server)
{
	#region Profile Tests
	/// <summary>
	/// Verifies the first save, a later save and a stale one.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task SaveProfile_Versions_AreChecked()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Sleep");
		await client.AssertFailsAsync(HttpStatusCode.NotFound, "Sleep.Profile.NotFound", HttpMethod.Get, "sleep/profile");

		var first = await client.SendAsync<SleepProfileView>(HttpMethod.Put, "sleep/profile", PlanningApi.Profile());
		var second = await client.SendAsync<SleepProfileView>(HttpMethod.Put, "sleep/profile", PlanningApi.Profile(first.Version, "06:00:00"));

		Assert.Equal(1, first.Version);
		Assert.Equal(2, second.Version);
		var stored = await client.GetAsync<SleepProfileView>("sleep/profile");
		Assert.Equal(new TimeOnly(6, 0), stored.Settings.EarliestWake);
		Assert.Equal(7, stored.Settings.Days.Count);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Sleep.Profile.VersionMismatch", HttpMethod.Put, "sleep/profile", PlanningApi.Profile(1));
	}

	/// <summary>
	/// Verifies that a request without the required values is refused.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task SaveProfile_MissingValues_Returns400()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Sleep");

		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Put, "sleep/profile", new { expectedVersion = 0 });
	}

	/// <summary>
	/// Verifies that a switched off feature stops every sleep operation.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Sleep_FeatureOff_Returns403()
	{
		using var client = await server.Api.CreateSignedInClientAsync();

		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Get, "sleep/profile");
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Put, "sleep/profile", PlanningApi.Profile());
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Get, "schedule/alarms");
	}
	#endregion

	#region Log Tests
	/// <summary>
	/// Verifies manual nights, the unique wake date, deletion and ownership.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task LogSleep_ManualNight_IsUniquePerDateAndPrivate()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		using var other = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Sleep");
		await other.EnableAsync("Sleep");
		var night = new { bedAtUtc = "2027-01-10T22:00:00Z", wokeAtUtc = "2027-01-11T06:00:00Z", source = "Manual", quality = 4, operationId = Guid.CreateVersion7(), recordedAtUtc = DateTimeOffset.UtcNow };

		var log = await client.PostAsync<SleepLogView>("sleep/logs", night);

		Assert.Equal(new DateOnly(2027, 1, 11), log.Date);
		Assert.Equal(480, log.DurationMinutes);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Sleep.Log.DateTaken", HttpMethod.Post, "sleep/logs", night with { operationId = Guid.CreateVersion7() });
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Sleep.Log.NotFound", HttpMethod.Delete, $"sleep/logs/{log.Id}");
		Assert.Single(await client.GetAsync<List<SleepLogView>>("sleep/logs?from=2027-01-11&to=2027-01-11"));
		Assert.Empty(await other.GetAsync<List<SleepLogView>>("sleep/logs?from=2027-01-11&to=2027-01-11"));
		using var deleted = await client.SendAsync(HttpMethod.Delete, $"sleep/logs/{log.Id}");
		Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
	}

	/// <summary>
	/// A repeated submission answers with the stored night, and the same identifier with other content is refused.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task LogSleep_SameOperationTwice_StoresOneNight()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Sleep");
		var night = new
		{
			bedAtUtc = "2027-02-10T22:00:00Z",
			wokeAtUtc = "2027-02-11T06:00:00Z",
			source = "Manual",
			operationId = Guid.CreateVersion7(),
			recordedAtUtc = DateTimeOffset.UtcNow,
		};

		var first = await client.PostAsync<SleepLogView>("sleep/logs", night);
		var again = await client.PostAsync<SleepLogView>("sleep/logs", night);

		Assert.Equal(first.Id, again.Id);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, null, HttpMethod.Post, "sleep/logs", night with { wokeAtUtc = "2027-02-11T07:00:00Z" });
		Assert.Single(await client.GetAsync<List<SleepLogView>>("sleep/logs?from=2027-02-11&to=2027-02-11"));
	}

	/// <summary>
	/// Verifies that imports need Health Connect and that importing a record twice changes nothing.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task LogSleep_Import_NeedsFeatureAndIsStoredOnce()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Sleep");
		var night = new { bedAtUtc = "2027-01-10T22:00:00Z", wokeAtUtc = "2027-01-11T06:00:00Z", source = "HealthConnect", sourceId = "record-1", operationId = Guid.CreateVersion7(), recordedAtUtc = DateTimeOffset.UtcNow };
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Post, "sleep/logs", night);
		await client.SendAsync<JsonElement>(HttpMethod.Put, "privacy/consents/HealthConnectImport", new { textVersion = "2026-12" });
		await client.EnableAsync("HealthConnect");

		var first = await client.PostAsync<SleepLogView>("sleep/logs", night);
		var again = await client.PostAsync<SleepLogView>("sleep/logs", night with { wokeAtUtc = "2027-01-11T07:00:00Z" });

		Assert.Equal(first, again);
	}

	/// <summary>
	/// Verifies the limits of input and the weekly comparison.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task GetWeek_LoggedNights_AreSummarized()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Sleep");
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Get, "sleep/weeks/2027-01-12");
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Get, "sleep/logs?from=2027-01-01&to=2027-06-01");
		var tooShort = new { bedAtUtc = "2027-01-11T05:50:00Z", wokeAtUtc = "2027-01-11T06:00:00Z", source = "Manual", operationId = Guid.CreateVersion7(), recordedAtUtc = DateTimeOffset.UtcNow };
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Sleep.Log.DurationInvalid", HttpMethod.Post, "sleep/logs", tooShort);
		await client.PostAsync<SleepLogView>("sleep/logs", new { bedAtUtc = "2027-01-10T23:00:00Z", wokeAtUtc = "2027-01-11T06:00:00Z", source = "Manual", operationId = Guid.CreateVersion7(), recordedAtUtc = DateTimeOffset.UtcNow });

		var week = await client.GetAsync<SleepWeek>("sleep/weeks/2027-01-11");

		Assert.Equal(1, week.Week.NightsLogged);
		Assert.Equal(420, week.Week.AverageActualMinutes);
		Assert.Equal(0, week.PreviousWeek.NightsLogged);
	}

	/// <summary>
	/// Verifies that the export holds the sleep section.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Export_WithProfile_HoldsSleepSection()
	{
		using var client = await PlanningApi.CreatePlannerAsync(server);

		var export = await client.GetAsync<AccountExport>("account/export");

		var sleep = (JsonElement)export.Sections["sleep"];
		Assert.Equal(480, sleep.GetProperty("profile").GetProperty("sleepNeedMinutes").GetInt32());
	}
	#endregion
}
