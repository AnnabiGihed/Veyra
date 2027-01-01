namespace Veyra.ApiService.Tests.Features.Notifications;

using System.Net;
using Veyra.ApiService.Tests.Features.Catalog;
using Veyra.ApiService.Tests.Features.Today;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Activity;
using Veyra.Application.Features.Notifications.GetReminders;
using Veyra.Application.Features.Notifications.Settings;
using Veyra.Application.Features.Shopping;
using Veyra.Domain.Features.Notifications;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the shopping reminder and the evening summary.
/// </summary>
/// <param name="server">The database and the API.</param>
[Collection(ApiGroup.Name)]
public sealed class ShoppingReminderTests(PostgresServer server)
{
	#region Constants
	/// <summary>
	/// The days from today to the preferred shopping day.
	/// </summary>
	private const int DaysAhead = 3;
	#endregion

	#region Delivery Tests
	/// <summary>
	/// Verifies the reminder on the trip date and the summary the evening before.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Reminders_OpenList_RemindOnTheTripAndTheEveningBefore()
	{
		var (client, list) = await CreateShopperAsync();
		using var owner = client;

		var reminders = await ReadShoppingAsync(client);
		var trip = await client.GetAsync<TripSuggestion>($"shopping/lists/{list.Id}/trip");

		Assert.Equal(["ShoppingEveningSummary", "ShoppingTrip"], reminders.Select(reminder => reminder.Items[0].Code), StringComparer.Ordinal);
		Assert.Equal(DayApi.Day(DaysAhead), trip.Trip?.Date);
		Assert.True(reminders[0].AtUtc < reminders[1].AtUtc);
	}
	#endregion

	#region Silence Tests
	/// <summary>
	/// Verifies silence when the kind is off, in quiet hours and when nothing is left of the budget.
	/// </summary>
	/// <param name="budget">The daily budget.</param>
	/// <param name="quietFrom">The start of the quiet hours.</param>
	/// <param name="quietTo">The end of the quiet hours.</param>
	/// <param name="disabled">The kind switched off.</param>
	/// <param name="reason">The reason the proposals are left out.</param>
	/// <returns>A task that represents the test.</returns>
	[Theory]
	[InlineData(20, null, null, "Shopping", DropReason.CategoryOff)]
	[InlineData(20, "17:00:00", "19:00:00", null, DropReason.QuietHours)]
	[InlineData(0, null, null, null, DropReason.DailyBudget)]
	public async Task Reminders_NotAllowed_StaySilent(int budget, string? quietFrom, string? quietTo, string? disabled, DropReason reason)
	{
		var (client, _) = await CreateShopperAsync();
		using var owner = client;
		var current = await client.GetAsync<NotificationSettingsView>("notifications/settings");
		await client.SendAsync<NotificationSettingsView>(
			HttpMethod.Put,
			"notifications/settings",
			DayApi.Settings(current.Version, budget, quietFrom, quietTo, disabled));

		var view = await client.GetAsync<ReminderScheduleView>("reminders?days=14");

		Assert.Empty(view.Reminders);
		Assert.Equal([reason, reason], view.Dropped.Select(drop => drop.Reason));
	}

	/// <summary>
	/// Verifies silence once the trip is completed or skipped.
	/// </summary>
	/// <param name="action">The way the list is closed.</param>
	/// <returns>A task that represents the test.</returns>
	[Theory]
	[InlineData("completion")]
	[InlineData("skip")]
	public async Task Reminders_ClosedList_StaySilent(string action)
	{
		var (client, list) = await CreateShopperAsync();
		using var owner = client;

		using var closed = await client.SendAsync(
			HttpMethod.Post,
			$"shopping/lists/{list.Id}/{action}",
			new { expectedVersion = list.Version, addToPantry = false });
		Assert.Equal(HttpStatusCode.OK, closed.StatusCode);

		Assert.Empty(await ReadShoppingAsync(client));
	}
	#endregion

	#region Budget Tests
	/// <summary>
	/// Verifies that a completed trip keeps its place in the budget, so that the reminder it pushed out stays out.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Reminders_CompletedList_KeepsDroppedOneDropped()
	{
		var (client, list) = await CreateShopperAsync();
		using var owner = client;
		await client.EnableAsync("Activity");
		var current = await client.GetAsync<NotificationSettingsView>("notifications/settings");
		await client.SendAsync<NotificationSettingsView>(HttpMethod.Put, "notifications/settings", DayApi.Settings(current.Version, 1));
		await client.PostAsync<ActivityPlanView>("activity/plans", new
		{
			weekday = DayApi.Day(DaysAhead).DayOfWeek,
			anchor = "AtTime",
			time = "20:00:00",
			kind = "Run",
			minutes = 30,
			isOutdoor = false,
			preparationMinutes = 0,
			travelMinutes = 0,
		});
		var before = await client.GetAsync<ReminderScheduleView>($"reminders?days={DaysAhead + 1}");

		using var closed = await client.SendAsync(
			HttpMethod.Post,
			$"shopping/lists/{list.Id}/completion",
			new { expectedVersion = list.Version, addToPantry = false });
		closed.EnsureSuccessStatusCode();
		var after = await client.GetAsync<ReminderScheduleView>($"reminders?days={DaysAhead + 1}");

		Assert.DoesNotContain(before.Reminders, reminder => reminder.Category == ReminderCategory.Activity);
		Assert.DoesNotContain(after.Reminders, reminder => reminder.Category is ReminderCategory.Activity or ReminderCategory.Shopping);
		Assert.Contains(after.Dropped, drop => drop.Category == ReminderCategory.Activity && drop.Reason == DropReason.DailyBudget);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the coming shopping reminders.
	/// </summary>
	/// <param name="client">The person.</param>
	/// <returns>The reminders.</returns>
	private static async Task<List<ScheduledReminder>> ReadShoppingAsync(ApiClient client)
	{
		var view = await client.GetAsync<ReminderScheduleView>("reminders?days=14").ConfigureAwait(false);
		return [.. view.Reminders.Where(reminder => reminder.Category == ReminderCategory.Shopping)];
	}

	/// <summary>
	/// Creates a person with a list of one line, shopping in a few days with the evening summary on.
	/// </summary>
	/// <returns>The client and the list.</returns>
	private async Task<(ApiClient Client, ShoppingListView List)> CreateShopperAsync()
	{
		var client = await CatalogApi.CreatePersonAsync(server.Api, "Shopping").ConfigureAwait(false);
		await DayApi.AllowAllAsync(client).ConfigureAwait(false);
		using var saved = await client.SendAsync(HttpMethod.Put, "shopping/preferences", new
		{
			shoppingDay = DayApi.Day(DaysAhead).DayOfWeek,
			shoppingTime = "17:30:00",
			storeIds = Array.Empty<Guid>(),
			channel = "Shelf",
			isEveningSummaryOn = true,
			eveningSummaryTime = "18:00:00",
			isLocationReminderOn = false,
			expectedVersion = 0,
		}).ConfigureAwait(false);
		saved.EnsureSuccessStatusCode();
		var list = await client.PostAsync<ShoppingListView>("shopping/lists", new { from = DayApi.Date(1), to = DayApi.Date(7) }).ConfigureAwait(false);
		var filled = await client
			.PostAsync<ShoppingListView>($"shopping/lists/{list.Id}/lines", new { name = "Candles", quantity = 2, unit = "Piece" })
			.ConfigureAwait(false);
		return (client, filled);
	}
	#endregion
}
