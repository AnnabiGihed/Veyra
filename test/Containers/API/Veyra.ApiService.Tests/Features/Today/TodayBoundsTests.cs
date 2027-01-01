namespace Veyra.ApiService.Tests.Features.Today;

using System.Net;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Veyra.ApiService.Tests.Features.Catalog;
using Veyra.ApiService.Tests.Features.Scheduling;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts;
using Veyra.Application.Features.Notifications.GetReminders;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Scheduling;
using Veyra.Application.Features.Shopping;
using Veyra.Application.Features.Supplements;
using Veyra.Application.Features.Today;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the dates and modules Today reads and the input the API refuses.
/// </summary>
/// <param name="server">The database and the API.</param>
[Collection(ApiGroup.Name)]
public sealed class TodayBoundsTests(PostgresServer server)
{
	#region Date Tests
	/// <summary>
	/// Verifies the window of dates Today answers.
	/// </summary>
	/// <param name="offset">The days from today.</param>
	/// <param name="isAllowed">Whether the date is answered.</param>
	/// <returns>A task that represents the test.</returns>
	[Theory]
	[InlineData(-367, false)]
	[InlineData(-365, true)]
	[InlineData(13, true)]
	[InlineData(16, false)]
	public async Task Today_Date_IsBounded(int offset, bool isAllowed)
	{
		using var client = await server.Api.CreateSignedInClientAsync();

		using var response = await client.SendAsync(HttpMethod.Get, $"today?date={DayApi.Date(offset)}");

		Assert.Equal(isAllowed ? HttpStatusCode.OK : HttpStatusCode.BadRequest, response.StatusCode);
	}

	/// <summary>
	/// Verifies that a date the calendar cannot count from is refused instead of failing.
	/// </summary>
	/// <param name="path">The request.</param>
	/// <returns>A task that represents the test.</returns>
	[Theory]
	[InlineData("tracking/weeks/0001-01-01")]
	[InlineData("hydration/weeks/9999-12-27")]
	[InlineData("activity/sessions?from=9999-12-01&to=9999-12-31")]
	public async Task Get_DateOutOfReach_IsRefused(string path)
	{
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "FoodTracking", "Hydration", "Activity");

		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Get, path);
	}

	/// <summary>
	/// Verifies that only the alarm of the requested day is shown.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task Today_DayWithoutAlarm_ShowsNoOtherAlarm()
	{
		using var client = await PlanningApi.CreatePlannerAsync(server);
		await PlanningApi.ConfirmPlanAsync(client);

		var yesterday = await client.GetAsync<TodayView>($"today?date={DayApi.Date(-1)}");
		var planned = await client.GetAsync<TodayView>($"today?date={DayApi.Format(PlanningDates.WorkingDay())}");

		Assert.Null(yesterday.Sleep?.NextAlarm);
		Assert.Equal(PlanningDates.WorkingDay(), planned.Sleep?.NextAlarm?.Date);
	}
	#endregion

	#region List Input Tests
	/// <summary>
	/// Verifies that a null entry in a list of a request is refused as invalid input.
	/// </summary>
	/// <param name="method">The method.</param>
	/// <param name="path">The request.</param>
	/// <param name="body">The JSON body.</param>
	/// <returns>A task that represents the test.</returns>
	[Theory]
	[InlineData("PUT", "notifications/settings", """{"expectedVersion":0,"dailyBudget":1,"categories":[null]}""")]
	[InlineData("POST", "health/check-ins/answer", """{"topic":"BloodTest","outcome":"Discussed","notes":[null]}""")]
	[InlineData("POST", "health/guidance", """{"kind":"Dietitian","receivedOn":"2026-12-01","avoidIngredientTags":[null]}""")]
	[InlineData("PUT", "sleep/profile", """{"expectedVersion":0,"days":[null],"commuteMode":"Bike","commuteMinutes":0,"arrivalBufferMinutes":0,"variabilityBufferMinutes":0,"sleepNeedMinutes":480,"sleepOnsetMinutes":15,"windDownMinutes":30,"getUpMinutes":10,"morningBufferMinutes":10,"freeDayWake":"08:00:00"}""")]
	public async Task Send_NullListEntry_IsRefused(string method, string path, string body)
	{
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "HealthProfile", "ProfessionalGuidance", "Sleep");

		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Parse(method), path, JsonElement.Parse(body));
	}

	/// <summary>
	/// Verifies that a store with a null opening time is refused as invalid input.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task SaveStore_NullHours_IsRefused()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);

		await staff.AssertFailsAsync(
			HttpStatusCode.BadRequest,
			null,
			HttpMethod.Post,
			"admin/retail/stores",
			JsonElement.Parse("""{"chainId":"00000000-0000-0000-0000-000000000001","name":"Shop","address":"Brussels","latitude":50.8,"longitude":4.3,"hours":[null],"isVerified":true}"""));
	}
	#endregion

	#region Consent Tests
	/// <summary>
	/// Verifies that withdrawing a consent removes the sections and reminders of its modules and closes open proposals.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task WithdrawConsent_Modules_LeaveTodayAndRemindersAndProposals()
	{
		using var client = await PlanningApi.CreatePlannerAsync(server);
		await client.EnableAsync("Supplements");
		await DayApi.AllowAllAsync(client);
		await client.PostAsync<SupplementView>("supplements", DayApi.Supplement());
		var proposal = await client.PostAsync<ProposalView>("schedule/proposals", body: null);
		var before = await client.GetAsync<ReminderScheduleView>("reminders?days=3");

		await client.SendAsync<PrivacyOverview>(HttpMethod.Delete, "privacy/consents/HealthData", body: null);
		var today = await client.GetAsync<TodayView>("today");
		var after = await client.GetAsync<ReminderScheduleView>("reminders?days=3");
		await client.EnableAsync("Sleep");

		Assert.NotEmpty(before.Reminders);
		Assert.Equal(new TodayView(today.Date), today);
		Assert.Empty(after.Reminders);
		await client.AssertFailsAsync(HttpStatusCode.NotFound, null, HttpMethod.Get, $"schedule/proposals/{proposal.Id}");
	}
	#endregion

	#region Shopping Tests
	/// <summary>
	/// Verifies that a shopping trip reads the meals only while meal planning is on.
	/// </summary>
	/// <returns>A task that represents the test.</returns>
	[Fact]
	public async Task SuggestTrip_Meals_AreReadOnlyWhileOn()
	{
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "Shopping");
		await client.PostAsync<ShoppingListView>("shopping/lists", new { from = DayApi.Date(1), to = DayApi.Date(7) });
		var account = new AccountId((await client.GetAsync<AccountProfile>("account")).AccountId);

		var off = await CountDemandReadsAsync(account);
		await client.EnableAsync("Meals");
		var on = await CountDemandReadsAsync(account);

		Assert.Equal((0, 1), (off, on));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Suggests the trip of the open list and counts the reads of the meals.
	/// </summary>
	/// <param name="account">The account.</param>
	/// <returns>The reads.</returns>
	private async Task<int> CountDemandReadsAsync(AccountId account)
	{
		var demand = new RecordingDemandReader();
		var scope = server.Api.Services.CreateAsyncScope();
		await using (scope.ConfigureAwait(false))
		{
			var trips = ActivatorUtilities.CreateInstance<ShoppingTripReader>(scope.ServiceProvider, demand);
			var list = await scope.ServiceProvider.GetRequiredService<IShoppingListRepository>()
				.FindCurrentAsync(account, CancellationToken.None)
				.ConfigureAwait(false);
			Assert.NotNull(list);
			await trips.SuggestAsync(account, list, CancellationToken.None).ConfigureAwait(false);
		}

		return demand.Reads;
	}
	#endregion
}
