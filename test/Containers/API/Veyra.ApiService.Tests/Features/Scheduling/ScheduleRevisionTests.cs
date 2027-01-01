namespace Veyra.ApiService.Tests.Features.Scheduling;

using System.Globalization;
using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Scheduling;
using Veyra.Application.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies what a new revision of the plan keeps, at pinned times of the day.
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class ScheduleRevisionTests(PostgresServer server)
{
	#region Revision Tests
	/// <summary>
	/// Verifies that an earlier wake time that already passed does not take away today's pending alarm.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Confirm_EarlierWakeAlreadyPassed_KeepsTodaysAlarm()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await CreateSleeperAsync(api);
			var today = PlanningDates.WorkingDay();
			clock.Now = PlanningDates.At(today.AddDays(-1), 10);
			var first = await PlanningApi.ConfirmPlanAsync(client);
			clock.Now = PlanningDates.At(today, 6);
			await client.SendAsync<SleepProfileView>(HttpMethod.Put, "sleep/profile", PlanningApi.Profile(1, start: "08:10:00", commuteMinutes: 120));

			var second = await PlanningApi.ConfirmPlanAsync(client);

			var pending = first.Alarms.Single(alarm => alarm.Date == today);
			Assert.Equal(new TimeOnly(7, 0), pending.WakeLocal);
			Assert.Equal(pending, (await client.GetAsync<AlarmSchedule>("schedule/alarms")).Alarms[0]);
			Assert.Equal(today, second.FromDate);
		}
	}

	/// <summary>
	/// Verifies that a revision made after waking keeps what was already checked off today.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Confirm_AfterWaking_KeepsTodaysCheckOffs()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await CreateSleeperAsync(api);
			await client.EnableAsync("Routines");
			await PlanningApi.AddTaskAsync(client, "Shower");
			var today = PlanningDates.WorkingDay();
			clock.Now = PlanningDates.At(today.AddDays(-1), 10);
			var first = await PlanningApi.ConfirmPlanAsync(client);
			clock.Now = PlanningDates.At(today, 8);
			var occurrence = first.Tasks.Single(task => task.Date == today);
			using var done = await client.SendAsync(
				HttpMethod.Post,
				$"schedule/occurrences/{occurrence.StableId}/completion",
				new { operationId = Guid.CreateVersion7(), recordedAtUtc = clock.Now, isCompleted = true });

			var second = await PlanningApi.ConfirmPlanAsync(client);

			Assert.Equal(HttpStatusCode.NoContent, done.StatusCode);
			var kept = second.Tasks.Single(task => task.Date == today);
			Assert.Equal(occurrence.StableId, kept.StableId);
			Assert.NotNull(kept.CompletedAtUtc);
		}
	}

	/// <summary>
	/// Verifies that a proposal is stale once its first wake time passed, and that the plan in force stays.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Confirm_AfterFirstWake_Returns409AndKeepsPlan()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await CreateSleeperAsync(api);
			var today = PlanningDates.WorkingDay();
			clock.Now = PlanningDates.At(today.AddDays(-1), 10);
			await PlanningApi.ConfirmPlanAsync(client);
			clock.Now = PlanningDates.At(today, 10);
			var proposal = await client.PostAsync<ProposalView>("schedule/proposals", body: null);
			clock.Now = PlanningDates.At(today.AddDays(1), 9);

			await client.AssertFailsAsync(
				HttpStatusCode.Conflict,
				"Schedule.Proposal.Expired",
				HttpMethod.Post,
				$"schedule/proposals/{proposal.Id}/confirm",
				new { expectedVersion = proposal.Version, acceptConflicts = true });

			Assert.Equal(1, (await client.GetAsync<PlanView>("schedule/plan")).Revision);
		}
	}

	/// <summary>
	/// Verifies that a check-off made offline still counts after a revision that kept the task, and is refused once it is gone.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Complete_AfterRevision_FollowsWhetherTaskWasKept()
	{
		using var client = await PlanningApi.CreatePlannerAsync(server);
		var task = await PlanningApi.AddTaskAsync(client, "Shower");
		var occurrence = (await PlanningApi.ConfirmPlanAsync(client)).Tasks[^1];
		var path = $"schedule/occurrences/{occurrence.StableId}/completion";
		await PlanningApi.ConfirmPlanAsync(client);

		using var kept = await client.SendAsync(HttpMethod.Post, path, PlanningApi.Completion(Guid.CreateVersion7()));
		using var archived = await client.SendAsync(HttpMethod.Delete, $"routines/tasks/{task.Id}");
		await PlanningApi.ConfirmPlanAsync(client);

		Assert.Equal(HttpStatusCode.NoContent, kept.StatusCode);
		Assert.Equal(HttpStatusCode.NoContent, archived.StatusCode);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Schedule.Occurrence.Replaced", HttpMethod.Post, path, PlanningApi.Completion(Guid.CreateVersion7()));
	}

	/// <summary>
	/// Verifies that a check-off made offline on a day the newer revision no longer covers is applied to the history of that day.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Complete_DayBeforeNewRevision_IsKeptInHistory()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await CreateSleeperAsync(api);
			await client.EnableAsync("Routines");
			await PlanningApi.AddTaskAsync(client, "Shower");
			var today = PlanningDates.WorkingDay();
			clock.Now = PlanningDates.At(today.AddDays(-1), 10);
			var first = await PlanningApi.ConfirmPlanAsync(client);
			clock.Now = PlanningDates.At(today.AddDays(1), 9);
			var second = await PlanningApi.ConfirmPlanAsync(client);
			var occurrence = first.Tasks.Single(task => task.Date == today);

			using var done = await client.SendAsync(
				HttpMethod.Post,
				$"schedule/occurrences/{occurrence.StableId}/completion",
				new { operationId = Guid.CreateVersion7(), recordedAtUtc = PlanningDates.At(today, 8), isCompleted = true });

			Assert.Equal(HttpStatusCode.NoContent, done.StatusCode);
			Assert.True(second.FromDate > today);
			var path = string.Create(CultureInfo.InvariantCulture, $"schedule/days/{today:yyyy-MM-dd}");
			var history = await client.GetAsync<PlanDayView>(path);
			Assert.NotNull(Assert.Single(history.Tasks).CompletedAtUtc);
		}
	}

	/// <summary>
	/// Verifies that two confirmations made at the same time leave one active plan.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Confirm_Twice_InParallel_LeavesOneActivePlan()
	{
		using var client = await PlanningApi.CreatePlannerAsync(server);
		await PlanningApi.ConfirmPlanAsync(client);
		var proposal = await client.PostAsync<ProposalView>("schedule/proposals", body: null);
		var path = $"schedule/proposals/{proposal.Id}/confirm";
		var confirmation = new { expectedVersion = proposal.Version, acceptConflicts = true };

		var responses = await Task.WhenAll(client.SendAsync(HttpMethod.Post, path, confirmation), client.SendAsync(HttpMethod.Post, path, confirmation));

		Assert.Equal([HttpStatusCode.OK, HttpStatusCode.Conflict], responses.Select(response => response.StatusCode).Order());
		var export = await client.GetAsync<JsonElement>("account/export");
		var plans = export.GetProperty("sections").GetProperty("schedule").GetProperty("plans").EnumerateArray();
		Assert.Single(plans, plan => plan.GetProperty("isActive").GetBoolean());
		foreach (var response in responses)
		{
			response.Dispose();
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Signs in a person with sleep on who starts work at 08:10, which gives a wake time of 07:00.
	/// </summary>
	/// <param name="api">The host.</param>
	/// <returns>The client.</returns>
	private static async Task<ApiClient> CreateSleeperAsync(ApiFactory api)
	{
		var client = await api.CreateSignedInClientAsync().ConfigureAwait(false);
		await client.EnableAsync("Sleep").ConfigureAwait(false);
		await client.SendAsync<SleepProfileView>(HttpMethod.Put, "sleep/profile", PlanningApi.Profile(start: "08:10:00")).ConfigureAwait(false);
		return client;
	}
	#endregion
}
