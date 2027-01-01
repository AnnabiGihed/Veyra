namespace Veyra.ApiService.Tests.Features.Health;

using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.Activity;
using Veyra.Application.Features.HealthConnect;
using Veyra.Application.Features.Health;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks on real PostgreSQL that targets are withdrawn when a person stops being eligible, and the other
///               health safety rules.
/// </summary>
/// <param name="server">The database server.</param>
[Collection(ApiGroup.Name)]
public sealed class EligibilityTests(PostgresServer server)
{
	#region Withdrawal Tests
	/// <summary>
	/// Verifies that a birth date under 18 ends the confirmed and the proposed target.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task SaveProfile_UnderAge_WithdrawsTargets()
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);
		await ConfirmAsync(client);
		var open = await client.PostAsync<TargetProposalView>("health/targets/proposals", body: null);

		await client.SendAsync<HealthProfileView>(HttpMethod.Put, "health/profile", Profile(1, birthDate: HealthApi.Date(-16 * 365)));

		await AssertNoTargetAsync(client);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Health.Target.NotProposed", HttpMethod.Post, $"health/targets/proposals/{open.Target?.Id}/confirm");
	}

	/// <summary>
	/// Verifies that a weight outside the body mass range ends the target, and that deleting it does not bring the target back.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task LogWeight_OutsideBmiRange_WithdrawsTargets()
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);
		await ConfirmAsync(client);

		await client.PostAsync<WeightView>("health/weights", HealthApi.Weight(0, 140));

		await AssertNoTargetAsync(client);
	}

	/// <summary>
	/// Verifies that removing the newest weight judges eligibility on the weight that remains.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task DeleteWeight_RemainingWeightOutsideRange_WithdrawsTargets()
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);
		await client.PostAsync<WeightView>("health/weights", HealthApi.Weight(-3, 140));
		await ConfirmAsync(client);
		var newest = (await client.GetAsync<List<WeightView>>($"health/weights?from={HealthApi.Date(-1)}&to={HealthApi.Date(0)}"))[0];

		using var deleted = await client.SendAsync(HttpMethod.Delete, $"health/weights/{newest.Id}");

		Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
		await AssertNoTargetAsync(client);
	}

	/// <summary>
	/// Verifies that an imported weight is judged like a typed one.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Import_WeightOutsideRange_WithdrawsTargets()
	{
		using var client = await CreateImporterAsync();
		await ConfirmAsync(client);

		var tally = await client.PostAsync<ImportTally>("health-connect/imports", Batch(weight: new { date = HealthApi.Date(0), weightKg = 140, sourceId = "w-9" }));

		Assert.Equal(1, tally.Imported);
		await AssertNoTargetAsync(client);
	}

	/// <summary>
	/// Verifies that guidance limits the changed profile no longer fits give no number.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task SaveProfile_GuidanceNoLongerFits_WithdrawsAndRefuses()
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);
		await client.EnableAsync("ProfessionalGuidance");
		await client.SendAsync<HealthProfileView>(HttpMethod.Put, "health/profile", Profile(1, "Female"));
		var record = await client.PostAsync<GuidanceView>("health/guidance", new { kind = "Dietitian", receivedOn = HealthApi.Date(-1), maxKcal = 1300 });
		await client.PostAsync<GuidanceView>($"health/guidance/{record.Id}/application", body: null);
		await ConfirmAsync(client);

		await client.SendAsync<HealthProfileView>(HttpMethod.Put, "health/profile", Profile(2, "Unspecified"));

		await AssertNoTargetAsync(client);
		var refused = await client.PostAsync<TargetProposalView>("health/targets/proposals", body: null);
		Assert.Equal(TargetOutcome.Ineligible, refused.Outcome);
		Assert.Contains(TargetReason.GuidanceOutsideBounds, refused.Reasons);
		Assert.Null(refused.Target);
	}
	#endregion

	#region Gate Tests
	/// <summary>
	/// Verifies that previewing and applying guidance also need the health profile feature.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Guidance_PreviewAndApply_NeedHealthProfile()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("ProfessionalGuidance");
		var record = await client.PostAsync<GuidanceView>("health/guidance", new { kind = "Dietitian", receivedOn = HealthApi.Date(-1), maxKcal = 2000 });

		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Post, $"health/guidance/{record.Id}/preview");
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Post, $"health/guidance/{record.Id}/application");
		await client.EnableAsync("HealthProfile");
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Health.Profile.Missing", HttpMethod.Post, $"health/guidance/{record.Id}/application");
	}

	/// <summary>
	/// Verifies that the trend and an own water target need a usable policy while the raw weights do not.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task PolicyNotApproved_BlocksDerivedNumbersOnly()
	{
		var api = server.CreateApi(new Dictionary<string, string?>(StringComparer.Ordinal) { ["HealthPolicy:AllowUnreviewed"] = "false" });
		await using (api)
		{
			using var client = await HealthApi.CreateProfiledAsync(api);
			await client.EnableAsync("Hydration");
			var range = $"from={HealthApi.Date(-30)}&to={HealthApi.Date(0)}";

			Assert.Single(await client.GetAsync<List<WeightView>>($"health/weights?{range}"));
			await client.AssertFailsAsync(HttpStatusCode.Conflict, "Health.Policy.NotApproved", HttpMethod.Get, $"health/weights/trend?{range}");
			await client.AssertFailsAsync(HttpStatusCode.Conflict, "Health.Policy.NotApproved", HttpMethod.Put, "hydration/settings", WaterSettings(2000));
			await client.SendAsync<JsonElement>(HttpMethod.Put, "hydration/settings", WaterSettings(null));
		}
	}
	#endregion

	#region Tombstone And Replay Tests
	/// <summary>
	/// Verifies that a deleted imported weight and workout are not imported again, and only their number is exported.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Delete_ImportedRecords_StayDeleted()
	{
		using var client = await CreateImporterAsync();
		var day = HealthApi.Date(-1);
		var batch = Batch(
			weight: new { date = HealthApi.Date(0), weightKg = 81, sourceId = "w-1" },
			activity: new { kind = "Walk", minutes = 30, startedAtUtc = $"{day}T12:00:00Z", sourceId = "a-1" });
		await client.PostAsync<ImportTally>("health-connect/imports", batch);
		var weights = await client.GetAsync<List<WeightView>>($"health/weights?from={HealthApi.Date(0)}&to={HealthApi.Date(0)}");
		var sessions = await client.GetAsync<List<SessionView>>($"activity/sessions?from={day}&to={day}");
		using var weightGone = await client.SendAsync(HttpMethod.Delete, $"health/weights/{weights[0].Id}");
		using var sessionGone = await client.SendAsync(HttpMethod.Delete, $"activity/sessions/{sessions[0].Id}");

		var again = await client.PostAsync<ImportTally>("health-connect/imports", batch);

		Assert.Equal(new ImportTally(0, 2, 0), again);
		Assert.Empty(await client.GetAsync<List<SessionView>>($"activity/sessions?from={day}&to={day}"));
		var export = await client.GetAsync<AccountExport>("account/export");
		Assert.Equal(2, ((JsonElement)export.Sections["healthConnect"]).GetProperty("deletedImports").GetInt32());
		await client.AssertFailsAsync(
			HttpStatusCode.Conflict,
			"HealthConnect.Record.Deleted",
			HttpMethod.Post,
			"health/weights",
			new { date = HealthApi.Date(0), weightKg = 81, source = "HealthConnect", sourceId = "w-1", operationId = Guid.CreateVersion7(), recordedAtUtc = DateTimeOffset.UtcNow });
	}

	/// <summary>
	/// Verifies that a weight, a workout and a pause sent twice by the phone are stored once.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task PhoneCreates_Replayed_CountOnce()
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);
		await client.EnableAsync("Activity");
		var day = HealthApi.Date(-1);
		var weight = HealthApi.Weight(0, 81);
		var walk = new { kind = "Walk", minutes = 30, startedAtUtc = $"{day}T12:00:00Z", source = "Manual", operationId = Guid.CreateVersion7(), recordedAtUtc = DateTimeOffset.UtcNow };
		var pause = new { reason = "Sick", from = day, operationId = Guid.CreateVersion7(), recordedAtUtc = DateTimeOffset.UtcNow };

		var firstWeight = await client.PostAsync<WeightView>("health/weights", weight);
		var firstWalk = await client.PostAsync<SessionView>("activity/sessions", walk);
		var firstPause = await client.PostAsync<PauseView>("activity/pauses", pause);

		Assert.Equal(firstWeight, await client.PostAsync<WeightView>("health/weights", weight));
		Assert.Equal(firstWalk.Id, (await client.PostAsync<SessionView>("activity/sessions", walk)).Id);
		Assert.Equal(firstPause.Id, (await client.PostAsync<PauseView>("activity/pauses", pause)).Id);
		Assert.Single(await client.GetAsync<List<SessionView>>($"activity/sessions?from={day}&to={day}"));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the body of a health profile.
	/// </summary>
	/// <param name="expectedVersion">The version to replace.</param>
	/// <param name="reference">The formula reference.</param>
	/// <param name="birthDate">The birth date.</param>
	/// <returns>The body.</returns>
	private static object Profile(int expectedVersion, string reference = "Male", string birthDate = "1987-01-01") => new
	{
		birthDate,
		formulaReference = reference,
		heightCm = 180,
		activityLevel = "Moderate",
		concerns = Array.Empty<string>(),
		expectedVersion,
	};

	/// <summary>
	/// Builds the body of water settings.
	/// </summary>
	/// <param name="target">The own target, or null.</param>
	/// <returns>The body.</returns>
	private static object WaterSettings(int? target) => new
	{
		overrideTargetMl = target,
		quickAmountsMl = new[] { 250 },
		wakingFrom = "07:00:00",
		wakingTo = "22:00:00",
		remindersEnabled = true,
		maxRemindersPerDay = 4,
		expectedVersion = 0,
	};

	/// <summary>
	/// Builds an import batch with at most one weight and one workout.
	/// </summary>
	/// <param name="weight">The weight record.</param>
	/// <param name="activity">The workout record.</param>
	/// <returns>The body.</returns>
	private static object Batch(object? weight = null, object? activity = null) => new
	{
		weights = weight is null ? [] : new[] { weight },
		sleep = Array.Empty<object>(),
		activities = activity is null ? [] : new[] { activity },
		steps = Array.Empty<object>(),
	};

	/// <summary>
	/// Proposes and confirms a target.
	/// </summary>
	/// <param name="client">The client.</param>
	/// <returns>A task that completes when the target is active.</returns>
	private static async Task ConfirmAsync(ApiClient client)
	{
		var proposal = await client.PostAsync<TargetProposalView>("health/targets/proposals", body: null).ConfigureAwait(false);
		await client.PostAsync<TargetView>($"health/targets/proposals/{proposal.Target?.Id}/confirm", body: null).ConfigureAwait(false);
	}

	/// <summary>
	/// Asserts that no target is in force.
	/// </summary>
	/// <param name="client">The client.</param>
	/// <returns>A task that completes when the check is done.</returns>
	private static Task AssertNoTargetAsync(ApiClient client) =>
		client.AssertFailsAsync(HttpStatusCode.NotFound, "Health.Target.NotFound", HttpMethod.Get, "health/targets/current");

	/// <summary>
	/// Signs in a person with a profile who allows imports.
	/// </summary>
	/// <returns>The client.</returns>
	private async Task<ApiClient> CreateImporterAsync()
	{
		var client = await HealthApi.CreateProfiledAsync(server.Api).ConfigureAwait(false);
		await client.SendAsync<JsonElement>(HttpMethod.Put, "privacy/consents/HealthConnectImport", new { textVersion = PrivacySettings.CurrentTextVersion }).ConfigureAwait(false);
		await client.EnableAsync("HealthConnect", "Activity").ConfigureAwait(false);
		return client;
	}
	#endregion
}
