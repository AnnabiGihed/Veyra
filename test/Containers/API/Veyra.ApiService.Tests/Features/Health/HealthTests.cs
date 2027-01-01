namespace Veyra.ApiService.Tests.Features.Health;

using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.Health;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies profiles, weights, goals, targets and check-ins against the real database.
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class HealthTests(PostgresServer server)
{
	#region Static Instances
	/// <summary>
	/// The topic of the check-in.
	/// </summary>
	private static readonly string[] BloodTest = ["BloodTest"];

	/// <summary>
	/// The preparation notes a check-in answer sends.
	/// </summary>
	private static readonly string[] Notes = ["Ask about iron"];
	#endregion

	#region Profile Tests
	/// <summary>
	/// Verifies the versions of the profile and the input limits.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task SaveProfile_Versions_AreChecked()
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);

		var saved = await client.SendAsync<HealthProfileView>(HttpMethod.Put, "health/profile", HealthApi.Profile(1));

		Assert.Equal(2, saved.Version);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Health.Profile.VersionMismatch", HttpMethod.Put, "health/profile", HealthApi.Profile(1));
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Put, "health/profile", new { expectedVersion = 2 });
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Health.Weight.ValueInvalid", HttpMethod.Post, "health/weights", HealthApi.Weight(-2, 20));
	}

	/// <summary>
	/// Verifies that a switched off feature stops every health operation.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Health_FeatureOff_Returns403()
	{
		using var client = await server.Api.CreateSignedInClientAsync();

		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Get, "health/profile");
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Post, "health/targets/proposals");
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Get, "health/check-ins");
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Get, "health/guidance");
	}

	/// <summary>
	/// Verifies typed weights, their trend and ownership.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Weights_AreUniquePerDateAndPrivate()
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);
		using var other = await HealthApi.CreateProfiledAsync(server.Api);
		var range = $"from={HealthApi.Date(-30)}&to={HealthApi.Date(0)}";

		var weight = Assert.Single(await client.GetAsync<List<WeightView>>($"health/weights?{range}"));

		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Health.Weight.DateTaken", HttpMethod.Post, "health/weights", HealthApi.Weight(-1, 81));
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Health.Weight.NotFound", HttpMethod.Delete, $"health/weights/{weight.Id}");
		Assert.Equal(80m, Assert.Single(await client.GetAsync<List<WeightTrendPoint>>($"health/weights/trend?{range}")).TrendKg);
		using var deleted = await client.SendAsync(HttpMethod.Delete, $"health/weights/{weight.Id}");
		Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
	}
	#endregion

	#region Target Tests
	/// <summary>
	/// Verifies that only a confirmation activates targets and that stale proposals are refused.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Targets_ProposeAndConfirm_RequiresCurrentInputs()
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);
		using var other = await HealthApi.CreateProfiledAsync(server.Api);
		var proposal = await client.PostAsync<TargetProposalView>("health/targets/proposals", body: null);
		Assert.Equal(TargetOutcome.Eligible, proposal.Outcome);
		Assert.False(proposal.IsReviewed);
		await client.AssertFailsAsync(HttpStatusCode.NotFound, "Health.Target.NotFound", HttpMethod.Get, "health/targets/current");
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Health.Target.NotFound", HttpMethod.Post, $"health/targets/proposals/{proposal.Target?.Id}/confirm");
		await client.PostAsync<WeightView>("health/weights", HealthApi.Weight(0, 81));
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Health.Target.InputsChanged", HttpMethod.Post, $"health/targets/proposals/{proposal.Target?.Id}/confirm");

		var fresh = await client.PostAsync<TargetProposalView>("health/targets/proposals", body: null);
		var confirmed = await client.PostAsync<TargetView>($"health/targets/proposals/{fresh.Target?.Id}/confirm", body: null);

		Assert.Equal(TargetStatus.Active, confirmed.Status);
		Assert.Equal(confirmed.Id, (await client.GetAsync<TargetView>("health/targets/current")).Id);
		Assert.Null((await client.GetAsync<TargetSuggestionView>("health/targets/suggestion")).Suggestion);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Health.Target.NotProposed", HttpMethod.Post, $"health/targets/proposals/{confirmed.Id}/rejection");
		Assert.Equal(BmiClass.Overweight, (await client.GetAsync<BmiView>("health/bmi")).Class);
	}

	/// <summary>
	/// Verifies that a declared condition withdraws confirmed targets and gives reasons without numbers.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Targets_DeclaredConcern_GivesNoNumber()
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);
		var proposal = await client.PostAsync<TargetProposalView>("health/targets/proposals", body: null);
		await client.PostAsync<TargetView>($"health/targets/proposals/{proposal.Target?.Id}/confirm", body: null);
		await client.SendAsync<HealthProfileView>(HttpMethod.Put, "health/profile", HealthApi.Profile(1, "Diabetes"));

		var refused = await client.PostAsync<TargetProposalView>("health/targets/proposals", body: null);

		Assert.Equal(TargetOutcome.Ineligible, refused.Outcome);
		Assert.Null(refused.Target);
		Assert.NotNull(refused.Advice);
		await client.AssertFailsAsync(HttpStatusCode.NotFound, "Health.Target.NotFound", HttpMethod.Get, "health/targets/current");
	}

	/// <summary>
	/// Verifies that a goal that is too fast is refused and a possible one is stored.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Goal_TooFast_Returns409()
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);

		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Health.Goal.TooFast", HttpMethod.Put, "health/goal", new { kind = "Lose", targetWeightKg = 70, targetDate = HealthApi.Date(14) });
		var goal = await client.SendAsync<WeightGoalView>(HttpMethod.Put, "health/goal", new { kind = "Lose", targetWeightKg = 75 });

		Assert.Equal(80m, goal.StartWeightKg);
		using var deleted = await client.SendAsync(HttpMethod.Delete, "health/goal");
		Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
	}

	/// <summary>
	/// Verifies that without an approval or the development allowance no number is given.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Targets_PolicyNotApproved_Returns409()
	{
		var api = server.CreateApi(new Dictionary<string, string?>(StringComparer.Ordinal) { ["HealthPolicy:AllowUnreviewed"] = "false" });
		await using (api)
		{
			using var client = await HealthApi.CreateProfiledAsync(api);

			await client.AssertFailsAsync(HttpStatusCode.Conflict, "Health.Policy.NotApproved", HttpMethod.Post, "health/targets/proposals");
			await client.AssertFailsAsync(HttpStatusCode.Conflict, "Health.Policy.NotApproved", HttpMethod.Get, "health/targets/current");
			await client.AssertFailsAsync(HttpStatusCode.Conflict, "Health.Policy.NotApproved", HttpMethod.Get, "health/bmi");
		}
	}
	#endregion

	#region Guidance Tests
	/// <summary>
	/// Verifies preview, bounds, application, ownership and the effect on a new proposal.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Guidance_Apply_IsBoundedAndShapesProposals()
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);
		using var other = await HealthApi.CreateProfiledAsync(server.Api);
		await client.EnableAsync("ProfessionalGuidance");
		await other.EnableAsync("ProfessionalGuidance");
		var unsafeContent = new { kind = "Dietitian", receivedOn = HealthApi.Date(-1), maxKcal = 800 };
		var record = await client.PostAsync<GuidanceView>("health/guidance", unsafeContent);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Health.Guidance.OutsideBounds", HttpMethod.Post, $"health/guidance/{record.Id}/application");
		var revision = new { content = new { kind = "Dietitian", receivedOn = HealthApi.Date(-1), maxKcal = 2000 }, expectedVersion = record.Version };
		var revised = await client.SendAsync<GuidanceView>(HttpMethod.Put, $"health/guidance/{record.Id}", revision);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Health.Guidance.VersionMismatch", HttpMethod.Put, $"health/guidance/{record.Id}", revision);
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Health.Guidance.NotFound", HttpMethod.Post, $"health/guidance/{record.Id}/application");

		var preview = await client.PostAsync<GuidancePreview>($"health/guidance/{record.Id}/preview", body: null);
		var applied = await client.PostAsync<GuidanceView>($"health/guidance/{record.Id}/application", body: null);
		var proposal = await client.PostAsync<TargetProposalView>("health/targets/proposals", body: null);

		Assert.Equal(2, revised.Revisions.Count);
		Assert.Equal(2000, preview.WithGuidance?.Values?.Kcal);
		Assert.Equal(2, applied.AppliedRevision);
		Assert.Equal(2000, proposal.Target?.Kcal);
		Assert.Equal(TargetOrigin.Professional, proposal.Target?.Origin);
		Assert.Equal(GuidanceStatus.Ended, (await client.PostAsync<GuidanceView>($"health/guidance/{record.Id}/end", body: null)).Status);
	}
	#endregion

	#region Check-in And Export Tests
	/// <summary>
	/// Verifies the preference, an answer and the export section.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task CheckInAndExport_AreStored()
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);
		var due = await client.SendAsync<CheckInView>(HttpMethod.Put, "health/check-ins/preference", new { isEnabled = true, intervalMonths = 6, topics = BloodTest });
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Health.CheckIn.AnswerInvalid", HttpMethod.Post, "health/check-ins/answer", new { topic = "BloodTest", outcome = "Planned" });

		var answered = await client.PostAsync<CheckInView>("health/check-ins/answer", new { topic = "BloodTest", outcome = "Discussed", notes = Notes });
		var export = await client.GetAsync<AccountExport>("account/export");

		Assert.True(due.IsDue);
		Assert.False(answered.IsDue);
		Assert.Equal("Ask about iron", Assert.Single(Assert.Single(answered.Answers).Notes));
		var health = (JsonElement)export.Sections["health"];
		Assert.Equal(1, health.GetProperty("weights").GetArrayLength());
		Assert.Equal(1, health.GetProperty("checkIns").GetArrayLength());
	}
	#endregion

	#region Concurrency Tests
	/// <summary>
	/// Verifies that two confirmations made at the same time activate one target and refuse the other.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Targets_ConfirmedInParallel_ActivatesOnce()
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);
		var first = await client.PostAsync<TargetProposalView>("health/targets/proposals", body: null);
		await client.PostAsync<TargetView>($"health/targets/proposals/{first.Target?.Id}/confirm", body: null);
		var proposal = await client.PostAsync<TargetProposalView>("health/targets/proposals", body: null);
		var path = $"health/targets/proposals/{proposal.Target?.Id}/confirm";

		var responses = await Task.WhenAll(client.SendAsync(HttpMethod.Post, path), client.SendAsync(HttpMethod.Post, path));

		Assert.Equal([HttpStatusCode.OK, HttpStatusCode.Conflict], responses.Select(response => response.StatusCode).Order());
		Assert.Equal(proposal.Target?.Id, (await client.GetAsync<TargetView>("health/targets/current")).Id);
		foreach (var response in responses)
		{
			response.Dispose();
		}
	}
	#endregion
}
