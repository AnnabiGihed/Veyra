namespace Veyra.ApiService.Tests.Features.Scheduling;

using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Veyra.ApiService.Tests.Features.Health;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Scheduling;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Routines;
using Veyra.Domain.Features.Scheduling;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies what planning shows and keeps: routines that are off, date limits and account deletion.
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class SchedulePrivacyTests(PostgresServer server)
{
	#region Privacy Tests
	/// <summary>
	/// Verifies that a proposal made with routines on shows no task once they are off.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task GetProposal_RoutinesSwitchedOff_ShowsNoTasks()
	{
		using var client = await PlanningApi.CreatePlannerAsync(server);
		await PlanningApi.AddTaskAsync(client, "Shower");
		var proposal = await client.PostAsync<ProposalView>("schedule/proposals", body: null);
		await client.SendAsync<PrivacyOverview>(HttpMethod.Delete, "privacy/features/Routines", body: null);

		var shown = await client.GetAsync<JsonElement>($"schedule/proposals/{proposal.Id}");

		Assert.NotEmpty(proposal.Days[0].Tasks);
		Assert.DoesNotContain("Shower", shown.ToString(), StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies that dates far from today and weeks outside the calendar years are refused.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Dates_OutsideTheWindow_Return400()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Sleep");
		var leave = new { kind = "Leave" };

		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Schedule.Override.DateOutOfRange", HttpMethod.Put, $"schedule/overrides/{HealthApi.Date(-40)}", leave);
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Schedule.Override.DateOutOfRange", HttpMethod.Put, $"schedule/overrides/{HealthApi.Date(400)}", leave);
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Get, "sleep/weeks/0001-01-01");
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Get, "sleep/weeks/2101-01-03");
	}

	/// <summary>
	/// Verifies that deleting the account removes every planning row.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task DeleteAccount_WithPlan_LeavesNoPlanningRows()
	{
		using var client = await PlanningApi.CreatePlannerAsync(server);
		var task = await PlanningApi.AddTaskAsync(client, "Shower");
		await client.SendAsync<DayOverrideView>(HttpMethod.Put, $"schedule/overrides/{HealthApi.Date(3)}", new { kind = "Leave" });
		var plan = await PlanningApi.ConfirmPlanAsync(client);
		await client.PostAsync<ProposalView>("schedule/proposals", body: null);
		var account = new AccountId((await client.GetAsync<AccountProfile>("account")).AccountId);
		var stableId = plan.Alarms[0].StableId;

		using var deleted = await client.SendAsync(HttpMethod.Delete, "account");

		Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
		var context = server.CreateContext();
		await using (context)
		{
			Assert.False(await context.Set<SchedulePlan>().AnyAsync(row => row.AccountId == account));
			Assert.False(await context.Set<ScheduleProposal>().AnyAsync(row => row.AccountId == account));
			Assert.False(await context.Set<DayOverride>().AnyAsync(row => row.AccountId == account));
			Assert.False(await context.Set<RoutineTask>().AnyAsync(row => row.AccountId == account));
			Assert.False(await context.Set<RoutineList>().AnyAsync(row => row.Id == account));
			Assert.False(await context.Set<SleepProfile>().AnyAsync(row => row.Id == account));
			var rows = await context.Database
				.SqlQuery<int>($"SELECT ((SELECT count(*) FROM planning.task_occurrences WHERE \"TaskId\" = {task.Id}) + (SELECT count(*) FROM planning.alarm_instances WHERE \"StableId\" = {stableId}))::int AS \"Value\"")
				.SingleAsync();
			Assert.Equal(0, rows);
		}
	}
	#endregion
}
