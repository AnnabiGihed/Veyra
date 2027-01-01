namespace Veyra.ApiService.Tests.Features.Hydration;

using System.Globalization;
using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Features.Health;
using Veyra.ApiService.Tests.Features.Scheduling;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.Hydration;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies water tracking against the real database.
/// </summary>
/// <param name="server">The shared server.</param>
[Collection(ApiGroup.Name)]
public sealed class HydrationTests(PostgresServer server)
{
	#region Entry Tests
	/// <summary>
	/// Verifies the missing target, replays, totals, ownership and the export.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task AddWater_Replay_CountsOnce()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		using var other = await server.Api.CreateSignedInClientAsync();
		await client.EnableAsync("Hydration");
		await other.EnableAsync("Hydration");
		var day = HealthApi.Date(-1);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Hydration.Target.Missing", HttpMethod.Get, $"hydration/days/{day}");
		await client.SendAsync<HydrationSettingsView>(HttpMethod.Put, "hydration/settings", Settings(2000, 0));
		var id = Guid.NewGuid();

		var first = await client.PostAsync<AddedWater>("hydration/entries", Drink(id, day, 250));
		var again = await client.PostAsync<AddedWater>("hydration/entries", Drink(id, day, 250) with { RecordedAtUtc = DateTimeOffset.UtcNow });

		Assert.Equal(first, again);
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Operation.Identifier.Reused", HttpMethod.Post, "hydration/entries", Drink(id, day, 300));
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Hydration.Entry.AmountInvalid", HttpMethod.Post, "hydration/entries", Drink(Guid.NewGuid(), day, 5));
		var view = await client.GetAsync<HydrationDayView>($"hydration/days/{day}");
		Assert.Equal((2000, 250, 1750), (view.Target.TargetMl, view.TotalMl, view.RemainingMl));
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Hydration.Entry.NotFound", HttpMethod.Delete, $"hydration/entries/{first.Id}");
		var export = await client.GetAsync<AccountExport>("account/export");
		Assert.Equal(1, ((JsonElement)export.Sections["hydration"]).GetProperty("entries").GetArrayLength());
		using var deleted = await client.SendAsync(HttpMethod.Delete, $"hydration/entries/{first.Id}");
		Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
	}

	/// <summary>
	/// Verifies the confirmed target with the adjustment of a hot day.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task GetDay_ConfirmedTarget_AddsHeat()
	{
		using var client = await HealthApi.CreateProfiledAsync(server.Api);
		await client.EnableAsync("Hydration");
		var proposal = await client.PostAsync<TargetProposalView>("health/targets/proposals", body: null);
		await client.PostAsync<TargetView>($"health/targets/proposals/{proposal.Target?.Id}/confirm", body: null);

		var view = await client.GetAsync<HydrationDayView>($"hydration/days/{HealthApi.Date(0)}?isHot=true");

		Assert.Equal(2900, view.Target.TargetMl);
		Assert.False(view.Target.IsOwnTarget);
		Assert.Equal("draft-2026-12", view.Target.PolicyVersion);
	}
	#endregion

	#region Settings Tests
	/// <summary>
	/// Verifies the feature switch, the limits, stale versions and the week.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task Settings_AreChecked()
	{
		using var client = await server.Api.CreateSignedInClientAsync();
		await client.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Get, "hydration/settings");
		await client.EnableAsync("Hydration");

		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Hydration.Settings.Invalid", HttpMethod.Put, "hydration/settings", Settings(500, 0));
		await client.AssertFailsAsync(HttpStatusCode.Conflict, "Hydration.Settings.VersionMismatch", HttpMethod.Put, "hydration/settings", Settings(2000, 3));
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Get, "hydration/weeks/2027-01-05");
		Assert.Equal(7, (await client.GetAsync<List<WaterDayTotal>>("hydration/weeks/2027-01-04")).Count);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds settings.
	/// </summary>
	/// <param name="target">The own target.</param>
	/// <param name="expectedVersion">The version that was read.</param>
	/// <returns>The body.</returns>
	private static object Settings(int target, int expectedVersion) => new
	{
		overrideTargetMl = target,
		quickAmountsMl = new[] { 250 },
		wakingFrom = "07:00:00",
		wakingTo = "22:00:00",
		remindersEnabled = true,
		maxRemindersPerDay = 4,
		expectedVersion,
	};

	/// <summary>
	/// Builds a drink at noon.
	/// </summary>
	/// <param name="operationId">The action.</param>
	/// <param name="day">The date.</param>
	/// <param name="amountMl">The amount.</param>
	/// <returns>The body.</returns>
	private static DrinkBody Drink(Guid operationId, string day, int amountMl) =>
		new(operationId, DateTimeOffset.UtcNow, $"{day}T12:00:00Z", amountMl, "Custom");
	#endregion

	#region Nested Types
	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : The body of a drink.
	/// </summary>
	/// <param name="OperationId">The action.</param>
	/// <param name="RecordedAtUtc">When it was recorded.</param>
	/// <param name="ConsumedAtUtc">When it was drunk.</param>
	/// <param name="AmountMl">The amount.</param>
	/// <param name="Source">How it was logged.</param>
	private sealed record DrinkBody(Guid OperationId, DateTimeOffset RecordedAtUtc, string ConsumedAtUtc, int AmountMl, string Source);
	#endregion

	#region Planned Day Tests
	/// <summary>
	/// Verifies that reminders follow the planned day while sleep planning is on, and the chosen hours once it is off.
	/// </summary>
	/// <returns>A task that completes when the test finished.</returns>
	[Fact]
	public async Task GetDay_WithPlan_RemindsBetweenWakeAndWindDown()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await api.CreateSignedInClientAsync();
			await client.EnableAsync("Sleep", "Hydration");
			await client.SendAsync<SleepProfileView>(HttpMethod.Put, "sleep/profile", PlanningApi.Profile());
			await client.SendAsync<HydrationSettingsView>(HttpMethod.Put, "hydration/settings", Settings(2000, 0));
			var today = PlanningDates.WorkingDay();
			clock.Now = PlanningDates.At(today.AddDays(-1), 10);
			var plan = await PlanningApi.ConfirmPlanAsync(client);
			clock.Now = PlanningDates.At(today, 5);
			var path = string.Create(CultureInfo.InvariantCulture, $"hydration/days/{today:yyyy-MM-dd}");
			var windDown = PlanningDates.LocalTime(plan.Days.Single(day => day.Date == today.AddDays(1)).WindDownAtUtc.GetValueOrDefault());

			var planned = await client.GetAsync<HydrationDayView>(path);
			await client.SendAsync<PrivacyOverview>(HttpMethod.Delete, "privacy/features/Sleep", body: null);
			var manual = await client.GetAsync<HydrationDayView>(path);

			Assert.NotEmpty(planned.NextReminders);
			var wake = PlanningDates.LocalTime(plan.Days.Single(day => day.Date == today).WakeAtUtc.GetValueOrDefault());
			Assert.All(planned.NextReminders, time => Assert.True(time > wake && time < windDown, $"{time} lies outside the planned day."));
			Assert.NotEqual(planned.NextReminders, manual.NextReminders);
		}
	}
	#endregion
}
