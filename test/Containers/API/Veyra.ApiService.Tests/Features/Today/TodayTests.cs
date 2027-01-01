namespace Veyra.ApiService.Tests.Features.Today;

using System.Net;
using Veyra.ApiService.Tests.Features.Scheduling;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Notifications.GetReminders;
using Veyra.Application.Features.Shopping;
using Veyra.Application.Features.Supplements;
using Veyra.Application.Features.Today;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the overview of a day over the API on PostgreSQL.
/// </summary>
/// <param name="server">The database and the API.</param>
[Collection(ApiGroup.Name)]
public sealed class TodayTests(PostgresServer server)
{
	#region Static Instances
	/// <summary>
	/// The quick amount of the person.
	/// </summary>
	private static readonly int[] QuickAmounts = [250];
	#endregion

	#region Today Tests
	/// <summary>
	/// Verifies that the modules that are on fill the day and that one switched off leaves it, with its reminders.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Today_ModulesOnAndOff_FollowTheSwitches()
	{
		using var client = await CreateBusyPersonAsync();
		var path = $"today?date={DayApi.Format(PlanningDates.WorkingDay())}";

		var full = await client.GetAsync<TodayView>(path);
		var before = await client.GetAsync<ReminderScheduleView>("reminders?days=3");

		Assert.NotNull(full.Sleep?.NextAlarm);
		Assert.NotEmpty(full.Routines?.Tasks ?? []);
		Assert.NotNull(full.Meals?.EmptyReason);
		Assert.NotNull(full.Hydration?.Day);
		Assert.Equal("NothingLogged", full.Food?.EmptyReason);
		Assert.NotNull(full.Activity);
		Assert.Single(full.Supplements?.Doses ?? []);
		Assert.Equal(1, full.Shopping?.OpenLines);
		Assert.NotNull(full.NextReminder);
		Assert.Contains(before.Reminders, reminder => reminder.Category == ReminderCategory.Supplement);
		Assert.Contains(before.Reminders, reminder => reminder.Category == ReminderCategory.Routine);
		Assert.Contains(before.Reminders, reminder => reminder.Category == ReminderCategory.Water);

		using var disabled = await client.SendAsync(HttpMethod.Delete, "privacy/features/Supplements");
		Assert.Equal(HttpStatusCode.OK, disabled.StatusCode);
		var reduced = await client.GetAsync<TodayView>(path);
		var after = await client.GetAsync<ReminderScheduleView>("reminders?days=3");

		Assert.Null(reduced.Supplements);
		Assert.NotNull(reduced.Routines);
		Assert.DoesNotContain(after.Reminders, reminder => reminder.Category == ReminderCategory.Supplement);
	}

	/// <summary>
	/// Verifies that a person with nothing on gets an empty day and no reminders.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Today_NothingOn_IsEmpty()
	{
		using var client = await server.Api.CreateSignedInClientAsync();

		var today = await client.GetAsync<TodayView>("today");
		var reminders = await client.GetAsync<ReminderScheduleView>("reminders?days=14");

		Assert.Equal(new TodayView(today.Date), today);
		Assert.Empty(reminders.Reminders);
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Get, "reminders?days=15");
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Get, "reminders");
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Creates a person with a confirmed plan and something in most modules.
	/// </summary>
	/// <returns>The client.</returns>
	private async Task<ApiClient> CreateBusyPersonAsync()
	{
		var client = await PlanningApi.CreatePlannerAsync(server).ConfigureAwait(false);
		await client.EnableAsync("Meals", "Hydration", "FoodTracking", "Activity", "Supplements", "Shopping").ConfigureAwait(false);
		await PlanningApi.AddTaskAsync(client, "Shower").ConfigureAwait(false);
		await PlanningApi.ConfirmPlanAsync(client).ConfigureAwait(false);
		await DayApi.AllowAllAsync(client).ConfigureAwait(false);
		using var water = await client.SendAsync(HttpMethod.Put, "hydration/settings", new
		{
			overrideTargetMl = 2000,
			quickAmountsMl = QuickAmounts,
			wakingFrom = "07:00:00",
			wakingTo = "22:00:00",
			remindersEnabled = true,
			maxRemindersPerDay = 4,
			expectedVersion = 0,
		}).ConfigureAwait(false);
		water.EnsureSuccessStatusCode();
		await client.PostAsync<SupplementView>("supplements", DayApi.Supplement()).ConfigureAwait(false);
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", new { from = DayApi.Date(1), to = DayApi.Date(7) }).ConfigureAwait(false);
		await client.PostAsync<ShoppingListView>($"shopping/lists/{list.Id}/lines", new { name = "Candles", quantity = 2, unit = "Piece" }).ConfigureAwait(false);
		return client;
	}
	#endregion
}
