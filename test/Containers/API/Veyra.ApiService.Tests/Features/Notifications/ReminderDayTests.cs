namespace Veyra.ApiService.Tests.Features.Notifications;

using Microsoft.Extensions.DependencyInjection;
using Veyra.ApiService.Tests.Features.Catalog;
using Veyra.ApiService.Tests.Features.Health;
using Veyra.ApiService.Tests.Features.Scheduling;
using Veyra.ApiService.Tests.Features.Today;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts;
using Veyra.Application.Features.Activity;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.Hydration;
using Veyra.Application.Features.Meals;
using Veyra.Application.Features.Notifications;
using Veyra.Application.Features.Notifications.GetReminders;
using Veyra.Application.Features.Notifications.Sources;
using Veyra.Application.Features.Shared;
using Veyra.Application.Features.Shopping;
using Veyra.Application.Features.Sleep;
using Veyra.Application.Features.Supplements;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Meals;
using Veyra.Domain.Features.Notifications;
using Veyra.Domain.Features.Pantry;
using Veyra.Domain.Features.Shopping;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that the reminders of a day stay put while the day passes, on a pinned clock.
/// </summary>
/// <param name="server">The database and the API.</param>
[Collection(ApiGroup.Name)]
public sealed class ReminderDayTests(PostgresServer server)
{
	#region Static Instances
	/// <summary>
	/// The quick amount of the person.
	/// </summary>
	private static readonly int[] QuickAmounts = [250];
	#endregion

	#region Budget Tests
	/// <summary>
	/// Verifies that recording a dose does not bring back the reminder the budget dropped.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Reminders_DoseRecorded_KeepsDroppedOneDropped()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await api.CreateSignedInClientAsync();
			await client.EnableAsync("Supplements");
			var day = PlanningDates.WorkingDay();
			clock.Now = PlanningDates.At(day, 10);
			await client.SendAsync<object>(HttpMethod.Put, "notifications/settings", DayApi.Settings(0, 1));
			var first = await client.PostAsync<SupplementView>("supplements", Supplement("20:00:00"));
			await client.PostAsync<SupplementView>("supplements", Supplement("21:00:00"));
			var before = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			using var taken = await client.SendAsync(
				HttpMethod.Put,
				$"supplements/{first.Id}/doses/{DayApi.Format(day)}/20:00:00",
				new { status = "Taken" });
			taken.EnsureSuccessStatusCode();
			var after = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			Assert.Equal(PlanningDates.At(day, 20), Assert.Single(before.Reminders).AtUtc);
			Assert.Empty(after.Reminders);
			Assert.Equal(PlanningDates.At(day, 21), Assert.Single(after.Dropped).AtUtc);
		}
	}
	#endregion

	#region Water Tests
	/// <summary>
	/// Verifies that the water reminders keep their moments and identifiers when time passes and water is drunk.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Reminders_Water_StayPutDuringTheDay()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await api.CreateSignedInClientAsync();
			await client.EnableAsync("Hydration");
			var day = PlanningDates.WorkingDay();
			clock.Now = PlanningDates.At(day, 5);
			await DayApi.AllowAllAsync(client);
			using var saved = await client.SendAsync(HttpMethod.Put, "hydration/settings", new
			{
				overrideTargetMl = 2000,
				quickAmountsMl = QuickAmounts,
				wakingFrom = "07:00:00",
				wakingTo = "22:00:00",
				remindersEnabled = true,
				maxRemindersPerDay = 4,
				expectedVersion = 0,
			});
			saved.EnsureSuccessStatusCode();
			var morning = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			clock.Now = PlanningDates.At(day, 12);
			using var drunk = await client.SendAsync(HttpMethod.Post, "hydration/entries", new
			{
				operationId = Guid.CreateVersion7(),
				recordedAtUtc = clock.Now,
				consumedAtUtc = clock.Now,
				amountMl = 250,
				source = "Custom",
			});
			drunk.EnsureSuccessStatusCode();
			var noon = await client.GetAsync<ReminderScheduleView>("reminders?days=1");
			var view = await client.GetAsync<HydrationDayView>($"hydration/days/{DayApi.Format(day)}");

			Assert.Equal(4, morning.Reminders.Count);
			Assert.Equal(morning.Reminders.Where(reminder => reminder.AtUtc > clock.Now).Select(reminder => reminder.Id), noon.Reminders.Select(reminder => reminder.Id));
			Assert.Equal(noon.Reminders.Select(reminder => PlanningDates.LocalTime(reminder.AtUtc)), view.NextReminders);
		}
	}
	#endregion

	#region Activity Tests
	/// <summary>
	/// Verifies that the lead time of an activity just after midnight reminds on the evening before.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Reminders_ActivityAfterMidnight_RemindsTheEveningBefore()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await api.CreateSignedInClientAsync();
			await client.EnableAsync("Activity");
			var day = PlanningDates.WorkingDay();
			clock.Now = PlanningDates.At(day, 10);
			await DayApi.AllowAllAsync(client);
			await client.PostAsync<ActivityPlanView>("activity/plans", new
			{
				weekday = day.AddDays(1).DayOfWeek,
				anchor = "AtTime",
				time = "00:10:00",
				kind = "Run",
				minutes = 30,
				isOutdoor = false,
				preparationMinutes = 30,
				travelMinutes = 0,
			});

			var view = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			var reminder = Assert.Single(view.Reminders, candidate => candidate.Category == ReminderCategory.Activity);
			Assert.Equal(new TimeOnly(23, 40), PlanningDates.LocalTime(reminder.AtUtc));
		}
	}
	#endregion

	#region Settled Tests
	/// <summary>
	/// Verifies that a session logged for the slot settles its reminder, also when another kind of activity was done.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Reminders_SessionOfOtherKindLoggedForThePlan_SettlesTheReminder()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await api.CreateSignedInClientAsync();
			await client.EnableAsync("Activity");
			var day = PlanningDates.WorkingDay();
			clock.Now = PlanningDates.At(day, 10);
			await DayApi.AllowAllAsync(client);
			var plan = await client.PostAsync<ActivityPlanView>("activity/plans", new
			{
				weekday = day.DayOfWeek,
				anchor = "AtTime",
				time = "20:00:00",
				kind = "Run",
				minutes = 30,
				isOutdoor = false,
			});
			var before = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			using var logged = await client.SendAsync(HttpMethod.Post, "activity/sessions", new
			{
				kind = "Walk",
				minutes = 30,
				startedAtUtc = clock.Now,
				source = "Manual",
				planId = plan.Id,
				operationId = Guid.CreateVersion7(),
				recordedAtUtc = clock.Now,
			});
			logged.EnsureSuccessStatusCode();
			var after = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			Assert.Single(before.Reminders, reminder => reminder.Category == ReminderCategory.Activity);
			Assert.DoesNotContain(after.Reminders, reminder => reminder.Category == ReminderCategory.Activity);
		}
	}
	#endregion

	#region Pause Tests
	/// <summary>
	/// Verifies that pausing activity does not bring back the reminder the budget dropped.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Reminders_ActivityPaused_KeepsDroppedOneDropped()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await api.CreateSignedInClientAsync();
			await client.EnableAsync("Activity", "Hydration");
			var day = PlanningDates.WorkingDay();
			clock.Now = PlanningDates.At(day, 10);
			await client.SendAsync<object>(HttpMethod.Put, "notifications/settings", DayApi.Settings(0, 1));
			await client.PostAsync<ActivityPlanView>("activity/plans", new
			{
				weekday = day.DayOfWeek,
				anchor = "AtTime",
				time = "20:00:00",
				kind = "Run",
				minutes = 30,
				isOutdoor = false,
				preparationMinutes = 0,
				travelMinutes = 0,
			});
			await SaveWaterAsync(client, 1000, 1000, "07:00:00", "22:00:00");
			var before = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			await client.PostAsync<PauseView>("activity/pauses", new
			{
				reason = "Sick",
				from = DayApi.Format(day),
				operationId = Guid.CreateVersion7(),
				recordedAtUtc = clock.Now,
			});
			var after = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			Assert.Equal(PlanningDates.At(day, 20), Assert.Single(before.Reminders).AtUtc);
			Assert.Empty(after.Reminders);
			Assert.Equal(Assert.Single(before.Dropped), Assert.Single(after.Dropped));
		}
	}
	#endregion

	#region Shopping Tests
	/// <summary>
	/// Verifies that today's trip stays at its time once that time passed, when work had moved it behind the chosen one.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Reminders_TripAfterWork_StaysWhenChosenTimePassed()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await api.CreateSignedInClientAsync();
			await client.EnableAsync("Sleep", "Shopping");
			await client.SendAsync<SleepProfileView>(HttpMethod.Put, "sleep/profile", PlanningApi.Profile());
			var day = PlanningDates.WorkingDay();
			clock.Now = PlanningDates.At(day, 9);
			await DayApi.AllowAllAsync(client);
			await SaveShoppingAsync(client, day, "10:00:00");
			var list = await client.PostAsync<ShoppingListView>("shopping/lists", new { from = DayApi.Format(day), to = DayApi.Format(day.AddDays(6)) });
			await client.PostAsync<ShoppingListView>($"shopping/lists/{list.Id}/lines", new { name = "Candles", quantity = 2, unit = "Piece" });
			var early = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			clock.Now = PlanningDates.At(day, 11);
			var later = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			var trip = Assert.Single(early.Reminders, reminder => reminder.Category == ReminderCategory.Shopping);
			Assert.Equal(PlanningDates.At(day, 17), trip.AtUtc);
			Assert.Equal(trip.Id, Assert.Single(later.Reminders, reminder => reminder.Category == ReminderCategory.Shopping).Id);
		}
	}

	/// <summary>
	/// Verifies that food to use today does not move today's trip with every synchronisation.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task ShoppingSource_PerishableDueToday_KeepsOneTime()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await api.CreateSignedInClientAsync();
			await client.EnableAsync("Meals", "Shopping");
			using var staff = await CatalogApi.CreateStaffAsync(api);
			var ingredients = await staff.GetAsync<PageResult<IngredientRecordView>>("admin/catalog/ingredients?pageSize=100");
			var perishable = ingredients.Items.First(item => item.Details.ShelfLifeDays <= 7).Id;
			var account = new AccountId((await client.GetAsync<AccountProfile>("account")).AccountId);
			var day = PlanningDates.WorkingDay();
			clock.Now = PlanningDates.At(day, 9);
			await SaveShoppingAsync(client, day.AddDays(3), "10:00:00");
			await AddListAsync(account, day, perishable);
			var demand = new RecordingDemandReader { Entries = [new DemandEntry(perishable, 1, QuantityUnit.Gram, day, [])] };

			clock.Now = PlanningDates.At(day, 11);
			var first = await ReadShoppingAsync(api, account, demand, clock.Now.Value);
			clock.Now = PlanningDates.At(day, 12);
			var second = await ReadShoppingAsync(api, account, demand, clock.Now.Value);

			Assert.Equal(PlanningDates.At(day, 10), Assert.Single(first).AtUtc);
			Assert.Equal(first, second);
		}
	}
	#endregion

	#region Meal Tests
	/// <summary>
	/// Verifies that skipping a meal does not bring back the meal the budget dropped.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Reminders_MealSkipped_KeepsDroppedOneDropped()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await api.CreateSignedInClientAsync();
			await client.EnableAsync("Meals");
			var monday = DateOnly.FromDateTime(DateTime.UtcNow);
			monday = monday.AddDays(7 - (((int)monday.DayOfWeek + 6) % 7));
			var week = DayApi.Format(monday);
			var proposal = await client.PostAsync<MealPlanView>($"meals/plans/{week}/proposals", new { seed = 1 });
			var active = await client.PostAsync<MealPlanView>($"meals/proposals/{proposal.Id}/confirm", new { expectedVersion = proposal.Version });
			var planned = active.Slots.Where(slot => slot.Date == monday && slot.State == SlotState.Planned).OrderBy(slot => slot.Kind).ToList();
			clock.Now = PlanningDates.At(monday, 6);
			await client.SendAsync<object>(HttpMethod.Put, "notifications/settings", DayApi.Settings(0, planned.Count - 1));
			var before = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			await client.SendAsync<MealPlanView>(
				HttpMethod.Put,
				$"meals/plans/{week}/slots/{planned[0].StableId}/eating-out",
				new { state = "Skipped", expectedRevision = active.Revision });
			var after = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			var dropped = Assert.Single(before.Dropped);
			Assert.Equal(dropped, Assert.Single(after.Dropped));
			Assert.Equal(before.Reminders.Skip(1).Select(reminder => reminder.Id), after.Reminders.Select(reminder => reminder.Id));
		}
	}
	#endregion

	#region Midnight And Exercise Tests
	/// <summary>
	/// Verifies that a drink after midnight settles the reminder that still belongs to the evening before.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Reminders_DrinkAfterMidnight_SettlesTheEveningBefore()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await api.CreateSignedInClientAsync();
			await client.EnableAsync("Hydration");
			var day = PlanningDates.WorkingDay();
			clock.Now = PlanningDates.At(day, 0);
			await DayApi.AllowAllAsync(client);
			await SaveNightWaterAsync(client);
			var before = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			clock.Now = PlanningDates.At(day, 0).AddMinutes(30);
			await DrinkAsync(client, PlanningDates.At(day, 0).AddMinutes(20));
			var after = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			var night = PlanningDates.At(day, 0).AddMinutes(50);
			Assert.Contains(before.Reminders, reminder => reminder.AtUtc == night);
			Assert.DoesNotContain(after.Reminders, reminder => reminder.AtUtc == night);
		}
	}

	/// <summary>
	/// Verifies that confirming a new plan after midnight leaves the reminders of the evening before where they were.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Reminders_NewPlanAfterMidnight_KeepsTheEveningBefore()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await api.CreateSignedInClientAsync();
			await client.EnableAsync("Sleep", "Hydration");
			await client.SendAsync<SleepProfileView>(HttpMethod.Put, "sleep/profile", PlanningApi.Profile(start: "12:00:00"));
			var day = WorkingDayWithoutAHolidayAfter();
			clock.Now = PlanningDates.At(day.AddDays(-1), 10);
			await DayApi.AllowAllAsync(client);
			await SaveNightWaterAsync(client);
			await PlanningApi.ConfirmPlanAsync(client);
			clock.Now = PlanningDates.At(day.AddDays(1), 0).AddMinutes(5);
			var before = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			await PlanningApi.ConfirmPlanAsync(client);
			var after = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			var night = before.Reminders.Where(reminder => PlanningDates.LocalTime(reminder.AtUtc).Hour < 7).ToList();
			Assert.NotEmpty(night);
			Assert.Subset(after.Reminders.Select(reminder => reminder.Id).ToHashSet(), night.Select(reminder => reminder.Id).ToHashSet());
		}
	}

	/// <summary>
	/// Verifies that logged exercise, which raises the target, moves no water reminder.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Reminders_Exercise_MovesNoWaterReminder()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await HealthApi.CreateProfiledAsync(api);
			await client.EnableAsync("Hydration", "Activity");
			var proposal = await client.PostAsync<TargetProposalView>("health/targets/proposals", body: null);
			await client.PostAsync<TargetView>($"health/targets/proposals/{proposal.Target?.Id}/confirm", body: null);
			var day = PlanningDates.WorkingDay();
			clock.Now = PlanningDates.At(day, 5);
			await DayApi.AllowAllAsync(client);
			await SaveWaterAsync(client, null, 500, "07:00:00", "22:00:00");
			var before = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			using var logged = await client.SendAsync(HttpMethod.Post, "activity/sessions", new
			{
				kind = "Run",
				minutes = 60,
				startedAtUtc = clock.Now,
				source = "Manual",
				operationId = Guid.CreateVersion7(),
				recordedAtUtc = clock.Now,
			});
			logged.EnsureSuccessStatusCode();
			var after = await client.GetAsync<ReminderScheduleView>("reminders?days=1");

			Assert.NotEmpty(before.Reminders);
			Assert.Equal(before.Reminders.Select(reminder => reminder.Id), after.Reminders.Select(reminder => reminder.Id));
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Saves shopping choices with a shopping day and time, without the evening summary.
	/// </summary>
	/// <param name="client">The person.</param>
	/// <param name="day">A date of the shopping day.</param>
	/// <param name="time">The chosen time.</param>
	/// <returns>A task that completes when the shopping preferences are saved.</returns>
	private static async Task SaveShoppingAsync(ApiClient client, DateOnly day, string time)
	{
		using var saved = await client.SendAsync(HttpMethod.Put, "shopping/preferences", new
		{
			shoppingDay = day.DayOfWeek,
			shoppingTime = time,
			storeIds = Array.Empty<Guid>(),
			channel = "Shelf",
			isEveningSummaryOn = false,
			eveningSummaryTime = "18:00:00",
			isLocationReminderOn = false,
			expectedVersion = 0,
		}).ConfigureAwait(false);
		saved.EnsureSuccessStatusCode();
	}

	/// <summary>
	/// Saves water reminders of the own target or the confirmed one.
	/// </summary>
	/// <param name="client">The person.</param>
	/// <param name="target">The own target, or nothing.</param>
	/// <param name="serving">The quick amount.</param>
	/// <param name="from">The start of the waking hours.</param>
	/// <param name="to">The end of the waking hours.</param>
	/// <returns>A task that completes when the hydration settings are saved.</returns>
	private static async Task SaveWaterAsync(ApiClient client, int? target, int serving, string from, string to)
	{
		using var saved = await client.SendAsync(HttpMethod.Put, "hydration/settings", new
		{
			overrideTargetMl = target,
			quickAmountsMl = new[] { serving },
			wakingFrom = from,
			wakingTo = to,
			remindersEnabled = true,
			maxRemindersPerDay = 12,
			expectedVersion = 0,
		}).ConfigureAwait(false);
		saved.EnsureSuccessStatusCode();
	}

	/// <summary>
	/// Saves water reminders of waking hours that run past midnight; the last one falls at ten to one.
	/// </summary>
	/// <param name="client">The person.</param>
	/// <returns>A task that completes when the settings with a window over midnight are saved.</returns>
	private static Task SaveNightWaterAsync(ApiClient client) => SaveWaterAsync(client, 3000, 250, "11:00:00", "02:00:00");

	/// <summary>
	/// Logs a drink.
	/// </summary>
	/// <param name="client">The person.</param>
	/// <param name="at">When it was drunk.</param>
	/// <returns>A task that completes when the drink is logged.</returns>
	private static async Task DrinkAsync(ApiClient client, DateTimeOffset at)
	{
		using var drunk = await client.SendAsync(HttpMethod.Post, "hydration/entries", new
		{
			operationId = Guid.CreateVersion7(),
			recordedAtUtc = at,
			consumedAtUtc = at,
			amountMl = 250,
			source = "Custom",
		}).ConfigureAwait(false);
		drunk.EnsureSuccessStatusCode();
	}

	/// <summary>
	/// Reads the shopping proposals of today from the source itself, with stand-in meals.
	/// </summary>
	/// <param name="api">The host.</param>
	/// <param name="account">The account.</param>
	/// <param name="demand">The needs of the meals.</param>
	/// <param name="now">The current instant.</param>
	/// <returns>The proposals of today.</returns>
	private static async Task<List<ReminderCandidate>> ReadShoppingAsync(ApiFactory api, AccountId account, IMealDemandReader demand, DateTimeOffset now)
	{
		var scope = api.Services.CreateAsyncScope();
		await using (scope.ConfigureAwait(false))
		{
			var trips = ActivatorUtilities.CreateInstance<ShoppingTripReader>(scope.ServiceProvider, demand);
			var source = ActivatorUtilities.CreateInstance<ShoppingReminderSource>(scope.ServiceProvider, trips);
			var zone = TimeZoneInfo.FindSystemTimeZoneById(Account.DefaultTimeZoneId);
			var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, zone).DateTime);
			var candidates = await source.ReadAsync(new ReminderWindow(account, today, today, zone, now), CancellationToken.None).ConfigureAwait(false);
			return [.. candidates];
		}
	}

	/// <summary>
	/// Stores a list with one line of an ingredient.
	/// </summary>
	/// <param name="account">The owner.</param>
	/// <param name="day">The first day of the list.</param>
	/// <param name="ingredientId">The ingredient.</param>
	/// <returns>A task that completes when the shopping list is stored.</returns>
	private async Task AddListAsync(AccountId account, DateOnly day, Guid ingredientId)
	{
		var line = new LineDraft(ingredientId, "Fresh", Needed: 1, FromStock: 0, QuantityUnit.Gram, ProductId: null, PackQuantity: null, Packs: null, Aisle.Other, []);
		var context = server.CreateContext();
		await using (context.ConfigureAwait(false))
		{
			context.Add(ShoppingList.Create(account, day, day.AddDays(6), string.Empty, [line], PlanningDates.At(day, 8)).Value);
			await context.SaveChangesAsync().ConfigureAwait(false);
		}
	}

	/// <summary>
	/// Gives a working date whose next date is no holiday either, so that both have waking hours past midnight.
	/// </summary>
	/// <returns>The date.</returns>
	private static DateOnly WorkingDayWithoutAHolidayAfter()
	{
		var day = PlanningDates.WorkingDay();
		while (BelgianHolidays.IsHoliday(day) || BelgianHolidays.IsHoliday(day.AddDays(1)))
		{
			day = day.AddDays(1);
		}

		return day;
	}

	/// <summary>
	/// Gives a supplement taken every day at one time.
	/// </summary>
	/// <param name="time">The time.</param>
	/// <returns>A supplement with one daily dose.</returns>
	private static object Supplement(string time) => new
	{
		name = $"Item {time}",
		kind = "Supplement",
		origin = "SelfChosen",
		doseText = "1 drop",
		weekdays = Enum.GetValues<DayOfWeek>(),
		times = new[] { time },
		remindersEnabled = true,
	};
	#endregion
}
