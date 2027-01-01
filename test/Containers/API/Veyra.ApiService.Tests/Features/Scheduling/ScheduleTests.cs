namespace Veyra.ApiService.Tests.Features.Scheduling;

using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Features.Health;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Scheduling;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies overrides, proposals, plans, alarms and check-offs against the real database.
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class ScheduleTests(PostgresServer server)
{
	#region Calendar Tests
	/// <summary>
	/// Verifies overrides, holidays and their input limits.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Overrides_SaveListDelete_Work()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Sleep");
		var date = HealthApi.Date(7);
		var range = $"from={HealthApi.Date(1)}&to={HealthApi.Date(14)}";
		await client.SendAsync<DayOverrideView>(HttpMethod.Put, $"schedule/overrides/{date}", new { kind = "Leave" });
		var changed = await client.SendAsync<DayOverrideView>(HttpMethod.Put, $"schedule/overrides/{date}", new { kind = "LateStart", startTime = "10:00:00" });

		Assert.Equal(changed, Assert.Single(await client.GetAsync<List<DayOverrideView>>($"schedule/overrides?{range}")));
		Assert.Equal(10, (await client.GetAsync<List<PublicHoliday>>("schedule/holidays?year=2027")).Count);
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Get, "schedule/holidays?year=2019");
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Schedule.Override.Invalid", HttpMethod.Put, $"schedule/overrides/{HealthApi.Date(8)}", new { kind = "EarlyStart" });
		using var removed = await client.SendAsync(HttpMethod.Delete, $"schedule/overrides/{date}");
		Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
		await client.AssertFailsAsync(HttpStatusCode.NotFound, "Schedule.Override.NotFound", HttpMethod.Delete, $"schedule/overrides/{date}");
	}
	#endregion

	#region Proposal Tests
	/// <summary>
	/// Verifies proposing, confirming, reading the plan and alarms, and ownership.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Confirm_Proposal_GivesPlanAndAlarms()
	{
		using var client = await PlanningApi.CreatePlannerAsync(server);
		using var other = await PlanningApi.CreatePlannerAsync(server);
		await PlanningApi.AddTaskAsync(client, "Shower");
		var proposal = await client.PostAsync<ProposalView>("schedule/proposals", body: null);
		Assert.Equal(14, proposal.Days.Count);
		Assert.All(proposal.Differences, difference => Assert.Equal(DayDifferenceKind.Added, difference.Kind));
		var confirmation = new { expectedVersion = proposal.Version, acceptConflicts = true };
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Schedule.Proposal.NotFound", HttpMethod.Get, $"schedule/proposals/{proposal.Id}");
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Schedule.Proposal.NotFound", HttpMethod.Post, $"schedule/proposals/{proposal.Id}/confirm", confirmation);

		var plan = await client.PostAsync<PlanView>($"schedule/proposals/{proposal.Id}/confirm", confirmation);

		Assert.Equal(1, plan.Revision);
		Assert.Equal(14, plan.Alarms.Count);
		Assert.Equal(14, plan.Tasks.Count);
		var alarms = await client.GetAsync<AlarmSchedule>("schedule/alarms");
		Assert.Equal(plan.Alarms.Where(alarm => alarm.RingAtUtc > DateTimeOffset.UtcNow), alarms.Alarms);
		var day = await client.GetAsync<PlanDayView>($"schedule/days/{plan.FromDate:yyyy-MM-dd}");
		Assert.Single(day.Tasks);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Schedule.Proposal.NotOpen", HttpMethod.Post, $"schedule/proposals/{proposal.Id}/confirm", confirmation);
		Assert.Equal(0, (await other.GetAsync<AlarmSchedule>("schedule/alarms")).Revision);
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Schedule.Plan.NotFound", HttpMethod.Get, "schedule/plan");
	}

	/// <summary>
	/// Verifies that a second revision keeps the stable identifiers of unchanged alarms.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Confirm_SecondRevision_KeepsAlarmIdentifiers()
	{
		using var client = await PlanningApi.CreatePlannerAsync(server);
		var first = await PlanningApi.ConfirmPlanAsync(client);

		var second = await PlanningApi.ConfirmPlanAsync(client);

		Assert.Equal(2, second.Revision);
		Assert.Equal(first.Alarms.Select(alarm => alarm.StableId), second.Alarms.Select(alarm => alarm.StableId));
		Assert.Equal(2, (await client.GetAsync<PlanView>("schedule/plan")).Revision);
	}

	/// <summary>
	/// Verifies that a replaced proposal, changed inputs, another version and unaccepted conflicts are refused.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Confirm_StaleProposal_Returns409()
	{
		using var client = await PlanningApi.CreatePlannerAsync(server);
		var replaced = await client.PostAsync<ProposalView>("schedule/proposals", body: null);
		var open = await client.PostAsync<ProposalView>("schedule/proposals", body: null);
		var accept = new { expectedVersion = 0, acceptConflicts = true };
		await client.AssertFailsAsync(HttpStatusCode.NotFound, "Schedule.Proposal.NotFound", HttpMethod.Get, $"schedule/proposals/{replaced.Id}");
		await client.AssertFailsAsync(HttpStatusCode.NotFound, "Schedule.Proposal.NotFound", HttpMethod.Post, $"schedule/proposals/{replaced.Id}/confirm", accept);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Schedule.Proposal.VersionMismatch", HttpMethod.Post, $"schedule/proposals/{open.Id}/confirm", new { expectedVersion = 5 });
		await PlanningApi.AddTaskAsync(client, "Shower");
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Schedule.Proposal.InputsChanged", HttpMethod.Post, $"schedule/proposals/{open.Id}/confirm", accept);

		await client.SendAsync<JsonElement>(HttpMethod.Put, "sleep/profile", PlanningApi.Profile(1, "10:00:00"));
		var conflicting = await client.PostAsync<ProposalView>("schedule/proposals", body: null);

		Assert.True(conflicting.NeedsAcceptance);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Schedule.Conflicts.NotAccepted", HttpMethod.Post, $"schedule/proposals/{conflicting.Id}/confirm", new { expectedVersion = 0 });
	}

	/// <summary>
	/// Verifies that a proposal needs a profile.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task CreateProposal_WithoutProfile_Returns404()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Sleep");

		await client.AssertFailsAsync(HttpStatusCode.NotFound, "Sleep.Profile.NotFound", HttpMethod.Post, "schedule/proposals");
	}
	#endregion

	#region Check-off Tests
	/// <summary>
	/// Verifies replays, reuse, ownership and replaced occurrences.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Complete_Replayed_AppliesOnce()
	{
		using var client = await PlanningApi.CreatePlannerAsync(server);
		using var other = await PlanningApi.CreatePlannerAsync(server);
		var task = await PlanningApi.AddTaskAsync(client, "Shower");

		// On a holiday the wake time is fixed, so a longer task keeps its start and would not be replaced.
		var workingDay = PlanningDates.WorkingDay();
		var occurrence = (await PlanningApi.ConfirmPlanAsync(client)).Tasks.Single(planned => planned.Date == workingDay);
		var path = $"schedule/occurrences/{occurrence.StableId}/completion";
		var operationId = Guid.CreateVersion7();
		var body = PlanningApi.Completion(operationId);

		using var first = await client.SendAsync(HttpMethod.Post, path, body);
		using var replay = await client.SendAsync(HttpMethod.Post, path, body);

		Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
		Assert.Equal(HttpStatusCode.NoContent, replay.StatusCode);
		Assert.NotNull((await client.GetAsync<PlanView>("schedule/plan")).Tasks.Single(planned => planned.Date == workingDay).CompletedAtUtc);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Operation.Identifier.Reused", HttpMethod.Post, path, PlanningApi.Completion(operationId, false));
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Schedule.Occurrence.NotFound", HttpMethod.Post, path, PlanningApi.Completion(Guid.CreateVersion7()));

		await client.SendAsync<JsonElement>(HttpMethod.Put, $"routines/tasks/{task.Id}", PlanningApi.Task("Shower", 25));
		await PlanningApi.ConfirmPlanAsync(client);

		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Schedule.Occurrence.Replaced", HttpMethod.Post, path, PlanningApi.Completion(Guid.CreateVersion7()));
	}
	#endregion

	#region Preview Tests
	/// <summary>
	/// Verifies that the previews answer from the plan without changing its alarms.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Previews_ConfirmedPlan_ChangeNothing()
	{
		using var client = await PlanningApi.CreatePlannerAsync(server);
		await PlanningApi.AddTaskAsync(client, "Shower");
		var plan = await PlanningApi.ConfirmPlanAsync(client);
		var day = plan.Days[1];

		var morning = await client.PostAsync<LateMorning>("schedule/running-late", new { date = day.Date, minutesLate = 60 });
		var at = Uri.EscapeDataString(day.LightsOutAtUtc!.Value.AddMinutes(45).ToString("O", System.Globalization.CultureInfo.InvariantCulture)); // Every day of this profile has lights-out.
		var night = await client.GetAsync<LateNight>($"schedule/late-night?at={at}");

		Assert.Single(morning.RemainingTasks);
		Assert.Equal(45, night.LostSleepMinutes);
		Assert.Equal(day.WakeAtUtc, night.WakeAtUtc);
		Assert.Equal(plan.Alarms, (await client.GetAsync<PlanView>("schedule/plan")).Alarms);
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Post, "schedule/running-late", new { date = day.Date, minutesLate = 0 });
		await client.AssertFailsAsync(HttpStatusCode.NotFound, "Schedule.Day.NotFound", HttpMethod.Post, "schedule/running-late", new { date = "2020-01-01", minutesLate = 5 });
	}
	#endregion

	#region Feature and Export Tests
	/// <summary>
	/// Verifies that switching sleep off removes the alarms from view and that routine tasks hide with routines off.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Features_SwitchedOff_HideTasksAndAlarms()
	{
		using var client = await PlanningApi.CreatePlannerAsync(server);
		await PlanningApi.AddTaskAsync(client, "Shower");
		await PlanningApi.ConfirmPlanAsync(client);
		await client.SendAsync<PrivacyOverview>(HttpMethod.Delete, "privacy/features/Routines", body: null);

		Assert.Empty((await client.GetAsync<PlanView>("schedule/plan")).Tasks);

		await client.SendAsync<PrivacyOverview>(HttpMethod.Delete, "privacy/features/Sleep", body: null);
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Get, "schedule/alarms");
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Post, "schedule/proposals");
	}

	/// <summary>
	/// Verifies that the export holds the schedule section.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Export_WithPlan_HoldsScheduleSection()
	{
		using var client = await PlanningApi.CreatePlannerAsync(server);
		await PlanningApi.ConfirmPlanAsync(client);

		var export = await client.GetAsync<AccountExport>("account/export");

		var schedule = (JsonElement)export.Sections["schedule"];
		Assert.Equal(1, schedule.GetProperty("plans")[0].GetProperty("revision").GetInt32());
		Assert.False(schedule.GetProperty("plans")[0].TryGetProperty("accountId", out _));
	}
	#endregion
}
