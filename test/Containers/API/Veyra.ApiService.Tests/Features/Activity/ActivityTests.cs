namespace Veyra.ApiService.Tests.Features.Activity;

using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Features.Health;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies activity plans, sessions, pauses and steps against the real database.
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class ActivityTests(PostgresServer server)
{
	#region Plan Tests
	/// <summary>
	/// Verifies the switch, validation, stale versions and ownership of plans.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Plans_AreCheckedAndPrivate()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		using var other = await server.Api.CreateSignedInClientAsync();
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Get, "activity/plans");
		await client.EnableAsync("Activity");
		await other.EnableAsync("Activity");
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Activity.Plan.Invalid", HttpMethod.Post, "activity/plans", Slot(3));

		var plan = await client.PostAsync<ActivityPlanView>("activity/plans", Slot(30));
		var change = new { slot = Slot(45), expectedVersion = plan.Version };
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Activity.Plan.NotFound", HttpMethod.Put, $"activity/plans/{plan.Id}", change);
		var changed = await client.SendAsync<ActivityPlanView>(HttpMethod.Put, $"activity/plans/{plan.Id}", change);

		Assert.Equal(45, changed.Slot.Minutes);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Activity.Plan.VersionMismatch", HttpMethod.Put, $"activity/plans/{plan.Id}", change);
		using var deleted = await client.SendAsync(HttpMethod.Delete, $"activity/plans/{plan.Id}");
		Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
	}
	#endregion

	#region Day Tests
	/// <summary>
	/// Verifies sessions with an estimate outside the budget, steps, pauses, the day and the export.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Day_ShowsWhatWasDone()
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);
		await client.EnableAsync("Activity");
		var day = HealthApi.Date(-1);
		var walk = Walk(day);

		var session = await client.PostAsync<SessionView>("activity/sessions", walk);
		await client.SendAsync<StepsView>(HttpMethod.Put, $"activity/steps/{day}", new { steps = 5000, source = "Manual" });
		await client.PostAsync<PauseView>("activity/pauses", Pause("Sick", HealthApi.Date(0)));
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Activity.Pause.Open", HttpMethod.Post, "activity/pauses", Pause("Rest", day));
		var view = await client.GetAsync<ActivityDayView>($"activity/days/{day}");
		var paused = await client.GetAsync<ActivityDayView>($"activity/days/{HealthApi.Date(0)}");
		await client.PostAsync<PauseView>("activity/pauses/end", new { lastDay = HealthApi.Date(0) });

		Assert.Equal(140, session.EstimatedKcal);
		Assert.False(session.IsIncludedInIntakeBudget);
		Assert.Equal(session.Id, Assert.Single(view.Done).Id);
		Assert.Equal(5000, view.Steps?.Steps);
		Assert.Null(view.Weather);
		Assert.NotNull(paused.Pause);
		var export = await client.GetAsync<AccountExport>("account/export");
		Assert.Equal(1, ((JsonElement)export.Sections["activity"]).GetProperty("sessions").GetArrayLength());
		using var deleted = await client.SendAsync(HttpMethod.Delete, $"activity/sessions/{session.Id}");
		Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the body of a walk recorded on the phone.
	/// </summary>
	/// <param name="day">The day of the walk.</param>
	/// <returns>The body.</returns>
	private static object Walk(string day) => new
	{
		kind = "Walk",
		minutes = 30,
		startedAtUtc = $"{day}T12:00:00Z",
		source = "Manual",
		operationId = Guid.CreateVersion7(),
		recordedAtUtc = DateTimeOffset.UtcNow,
	};

	/// <summary>
	/// Builds the body of a pause recorded on the phone.
	/// </summary>
	/// <param name="reason">The reason.</param>
	/// <param name="from">The first day.</param>
	/// <returns>The body.</returns>
	private static object Pause(string reason, string from) => new { reason, from, operationId = Guid.CreateVersion7(), recordedAtUtc = DateTimeOffset.UtcNow };

	/// <summary>
	/// Builds the body of a weekly slot.
	/// </summary>
	/// <param name="minutes">The duration.</param>
	/// <returns>The body.</returns>
	private static object Slot(int minutes) => new { weekday = "Monday", anchor = "AfterWork", kind = "Run", minutes, isOutdoor = true, indoorAlternative = "Strength" };
	#endregion
}
