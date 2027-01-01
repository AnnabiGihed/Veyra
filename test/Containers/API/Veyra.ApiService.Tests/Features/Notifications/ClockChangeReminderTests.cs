namespace Veyra.ApiService.Tests.Features.Notifications;

using Veyra.ApiService.Tests.Features.Scheduling;
using Veyra.ApiService.Tests.Features.Today;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Notifications.GetReminders;
using Veyra.Application.Features.Supplements;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies reminders and quiet hours across the clock changes of the home zone.
/// </summary>
/// <param name="server">The database and the API.</param>
[Collection(ApiGroup.Name)]
public sealed class ClockChangeReminderTests(PostgresServer server)
{
	#region Static Instances
	/// <summary>
	/// The last quiet minute and the first one after it.
	/// </summary>
	private static readonly string[] AroundQuietEnd = ["06:59:00", "07:00:00"];
	#endregion

	#region Clock Change Tests
	/// <summary>
	/// Verifies that local reminder and quiet times keep their wall-clock meaning on the night the clock moves. The dates lie
	/// in the past, because a session refuses a clock far ahead of its sign-in.
	/// </summary>
	/// <param name="date">The day of the change.</param>
	/// <param name="utcHourOfSeven">The UTC hour of seven o'clock local on that day.</param>
	/// <returns>A task that represents the test.</returns>
	[Theory]
	[InlineData("2026-03-29", 5)]
	[InlineData("2026-10-25", 6)]
	public async Task Reminders_ClockChange_FollowLocalTime(string date, int utcHourOfSeven)
	{
		var day = DateOnly.ParseExact(date, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await api.CreateSignedInClientAsync();
			await client.EnableAsync("Supplements");
			clock.Now = PlanningDates.At(day.AddDays(-1), 12);
			await client.SendAsync<object>(HttpMethod.Put, "notifications/settings", DayApi.Settings(0, 20, "22:00:00", "07:00:00"));
			await client.PostAsync<SupplementView>("supplements", new
			{
				name = "Vitamin D",
				kind = "Supplement",
				origin = "SelfChosen",
				doseText = "1 drop",
				weekdays = Enum.GetValues<DayOfWeek>(),
				times = AroundQuietEnd,
				remindersEnabled = true,
			});

			var view = await client.GetAsync<ReminderScheduleView>("reminders?days=2");

			var delivered = Assert.Single(view.Reminders);
			Assert.Equal(new DateTimeOffset(day, new TimeOnly(utcHourOfSeven, 0), TimeSpan.Zero), delivered.AtUtc);
			var quiet = Assert.Single(view.Dropped);
			Assert.Equal((DropReason.QuietHours, delivered.AtUtc.AddMinutes(-1)), (quiet.Reason, quiet.AtUtc));
		}
	}
	#endregion
}
