namespace Veyra.ApiService.Tests.Features.Activity;

using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.Activity;
using Veyra.Application.Features.Notifications.GetReminders;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies accepting the reschedule suggestion against the real database, on a host with a pinned clock.
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class ActivityRescheduleTests(PostgresServer server)
{
	#region Reschedule Tests
	/// <summary>
	/// Verifies that accepting moves one occurrence with its reminder, keeps the plan, and refuses stale or foreign requests.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Reschedule_Accepted_MovesOneOccurrence()
	{
		var today = DateOnly.FromDateTime(DateTime.UtcNow);
		var monday = today.AddDays(7 - (((int)today.DayOfWeek + 6) % 7));
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await api.CreateSignedInClientAsync();
			using var other = await api.CreateSignedInClientAsync();
			await client.EnableAsync("Activity");
			await other.EnableAsync("Activity");

			// The clock moves only after the sign-in, so that the tokens stay valid for the real time that checks them.
			clock.Now = Morning(monday);
			var plan = await client.PostAsync<ActivityPlanView>("activity/plans", Slot());
			clock.Now = Morning(monday.AddDays(1));
			var path = $"activity/plans/{plan.Id}/reschedule";
			var suggestion = (await client.GetAsync<ActivityDayView>($"activity/days/{Format(monday.AddDays(1))}")).Reschedule;
			Assert.NotNull(suggestion);
			var accept = new { missedOn = Format(suggestion.MissedOn), suggestedOn = Format(suggestion.SuggestedOn) };

			await other.AssertFailsAsync(HttpStatusCode.NotFound, "Activity.Plan.NotFound", HttpMethod.Post, path, accept);
			await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Post, path, new { missedOn = Format(monday) });
			await client.AssertFailsAsync(HttpStatusCode.Conflict, "Activity.Reschedule.Stale", HttpMethod.Post, path, new { missedOn = accept.missedOn, suggestedOn = Format(suggestion.SuggestedOn.AddDays(1)) });
			var moved = await client.PostAsync<ActivityPlanView>(path, accept);
			await client.AssertFailsAsync(HttpStatusCode.Conflict, "Activity.Reschedule.Stale", HttpMethod.Post, path, accept);

			Assert.Equal((plan.Slot, suggestion.MissedOn, suggestion.SuggestedOn), (moved.Slot, moved.RescheduledFrom, moved.RescheduledTo));
			var day = await client.GetAsync<ActivityDayView>($"activity/days/{Format(suggestion.SuggestedOn)}");
			Assert.Equal(plan.Id, Assert.Single(day.Planned).Id);
			Assert.Null(day.Reschedule);
			Assert.Empty((await client.GetAsync<ActivityDayView>($"activity/days/{Format(monday)}")).Planned);
			Assert.Single((await client.GetAsync<ActivityDayView>($"activity/days/{Format(monday.AddDays(7))}")).Planned);
			var reminders = await client.GetAsync<ReminderScheduleView>("reminders?days=7");
			var moment = Assert.Single(reminders.Reminders, reminder => reminder.Items.Any(item => item.SubjectId == plan.Id) && DateOnly.FromDateTime(reminder.AtUtc.UtcDateTime) < monday.AddDays(7));
			Assert.Equal(suggestion.SuggestedOn, DateOnly.FromDateTime(moment.AtUtc.UtcDateTime));
			var export = await client.GetAsync<AccountExport>("account/export");
			Assert.Equal(1, ((JsonElement)export.Sections["activity"]).GetProperty("reschedules").GetArrayLength());
		}
	}

	/// <summary>
	/// Verifies that a day other than today proposes nothing, so that coming occurrences are not reported as missed.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Day_OtherThanToday_ProposesNothing()
	{
		var today = DateOnly.FromDateTime(DateTime.UtcNow);
		var monday = today.AddDays(7 - (((int)today.DayOfWeek + 6) % 7));
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await api.CreateSignedInClientAsync();
			await client.EnableAsync("Activity");
			clock.Now = Morning(monday);
			await client.PostAsync<ActivityPlanView>("activity/plans", Slot());

			var later = await client.GetAsync<ActivityDayView>($"activity/days/{Format(monday.AddDays(1))}");

			Assert.Null(later.Reschedule);
		}
	}

	/// <summary>
	/// Verifies that accepting needs the activity feature.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Reschedule_FeatureOff_IsForbidden()
	{
		using var client = await server.Api.CreateSignedInClientAsync();

		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Post, $"activity/plans/{Guid.CreateVersion7()}/reschedule", new { missedOn = "2026-12-01", suggestedOn = "2026-12-02" });
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives the middle of a day.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <returns>The instant.</returns>
	private static DateTimeOffset Morning(DateOnly date) => new(date.ToDateTime(new TimeOnly(10, 0)), TimeSpan.Zero);

	/// <summary>
	/// Writes a date.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <returns>The text.</returns>
	private static string Format(DateOnly date) => date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

	/// <summary>
	/// Builds the body of a weekly slot in the evening of a Monday.
	/// </summary>
	/// <returns>The body.</returns>
	private static object Slot() => new { weekday = "Monday", anchor = "AtTime", time = "18:00:00", kind = "Walk", minutes = 30, isOutdoor = false };
	#endregion
}
