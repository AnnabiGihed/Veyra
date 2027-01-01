namespace Veyra.ApiService.Tests.Features.FoodTracking;

using System.Globalization;
using System.Net;
using System.Text.Json;
using Veyra.ApiService.Tests.Features.Catalog;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Accounts.ExportAccount;
using Veyra.Application.Features.FoodTracking;
using Veyra.Application.Features.FoodTracking.CopyDay;
using Veyra.Application.Features.FoodTracking.Day;
using Veyra.Application.Features.FoodTracking.Week;
using Veyra.Domain.Features.FoodTracking;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies logging, frozen values, replays, copies and summaries.
/// </summary>
/// <param name="server">The database server.</param>
[Collection(ApiGroup.Name)]
public sealed class FoodTrackingTests(PostgresServer server)
{
	#region Entry Tests
	/// <summary>
	/// A catalogue change after logging does not change the entry, even when its amount changes.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task LogFood_CatalogueEdited_KeepsTheSnapshot()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "FoodTracking");
		var food = await CatalogApi.PublishFoodAsync(staff, "Snapshot muesli");
		var entry = await client.PostAsync<FoodEntryView>("tracking/entries", Entry("Food", food.Id, 100));
		await staff.SendAsync<Application.Features.Catalog.FoodRecordView>(HttpMethod.Put, $"admin/catalog/foods/{food.Id}", CatalogApi.Food("Changed muesli", kcal: 900, expectedVersion: food.Version));

		var changed = await client.SendAsync<FoodEntryView>(HttpMethod.Put, $"tracking/entries/{entry.Id}", new { quantity = 200, expectedVersion = entry.Version });

		Assert.Equal((250, "Snapshot muesli"), (entry.Nutrients.Kcal, entry.Name));
		Assert.Equal((500, "Snapshot muesli"), (changed.Nutrients.Kcal, changed.Name));
	}

	/// <summary>
	/// A retried entry is stored once, and another account cannot touch it.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task LogFood_Retried_StoresOnce()
	{
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "FoodTracking");
		using var other = await CatalogApi.CreatePersonAsync(server.Api, "FoodTracking");
		var body = Entry("QuickAdd", null, 1, kcal: 320);

		var first = await client.PostAsync<FoodEntryView>("tracking/entries", body);
		var second = await client.PostAsync<FoodEntryView>("tracking/entries", body);

		Assert.Equal(first.Id, second.Id);
		var day = await client.GetAsync<DaySummaryView>($"tracking/days/{Date(0)}");
		Assert.Equal(320, day.Total.Kcal);
		Assert.True(day.IntakeBudgetExcludesActivity);
		await other.AssertFailsAsync(HttpStatusCode.NotFound, "Tracking.Entry.NotFound", HttpMethod.Delete, $"tracking/entries/{first.Id}");
	}

	/// <summary>
	/// A finished day under the minimum is flagged, can be copied onto today, and shows in the week, recent list and export.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task CopyDay_Yesterday_CopiesTheSnapshots()
	{
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "FoodTracking");
		await client.PostAsync<FoodEntryView>("tracking/entries", Entry("QuickAdd", null, 1, kcal: 400, days: -1));
		var yesterday = await client.GetAsync<DaySummaryView>($"tracking/days/{Date(-1)}");
		var copy = new { operationId = Guid.CreateVersion7(), recordedAtUtc = DateTimeOffset.UtcNow };

		var copied = await client.PostAsync<CopiedDayView>($"tracking/days/{Date(0)}/copies", copy);
		var again = await client.PostAsync<CopiedDayView>($"tracking/days/{Date(0)}/copies", copy);

		Assert.Contains(GetFoodDayQueryHandler.LowIntakeWarning, yesterday.Warnings, StringComparer.Ordinal);
		Assert.Equal(400, Assert.Single(copied.Entries).Nutrients.Kcal);
		Assert.Single(again.Entries);
		var monday = DateOnly.FromDateTime(DateTime.UtcNow);
		monday = monday.AddDays(-(((int)monday.DayOfWeek + 6) % 7));
		var week = await client.GetAsync<FoodWeekView>($"tracking/weeks/{monday.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}");
		Assert.Equal(7, week.Days.Count);
		Assert.Single(await client.GetAsync<List<FoodEntryView>>("tracking/recent"));
		var export = await client.GetAsync<AccountExport>("account/export");
		Assert.Contains("\"foodTracking\"", JsonSerializer.Serialize(export, ApiClient.Json), StringComparison.Ordinal);
	}

	/// <summary>
	/// Logging needs the feature and an amount already eaten.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task LogFood_Invalid_IsRefused()
	{
		using var off = await server.Api.CreateSignedInClientAsync();
		await off.AssertFailsAsync(HttpStatusCode.Forbidden, "Privacy.Feature.Disabled", HttpMethod.Post, "tracking/entries", Entry("QuickAdd", null, 1, kcal: 1));
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "FoodTracking");

		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Tracking.Entry.InFuture", HttpMethod.Post, "tracking/entries", Entry("QuickAdd", null, 1, kcal: 1, days: 2));
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Tracking.Entry.Invalid", HttpMethod.Post, "tracking/entries", Entry("QuickAdd", null, 1));
		await client.AssertFailsAsync(HttpStatusCode.NotFound, "Catalog.Food.NotFound", HttpMethod.Post, "tracking/entries", Entry("Food", Guid.CreateVersion7(), 1));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Writes a date relative to today.
	/// </summary>
	/// <param name="days">The days from today.</param>
	/// <returns>The text.</returns>
	private static string Date(int days) => DateOnly.FromDateTime(DateTime.UtcNow).AddDays(days).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

	/// <summary>
	/// Builds a replayable entry.
	/// </summary>
	/// <param name="source">Where it comes from.</param>
	/// <param name="referenceId">The food or recipe.</param>
	/// <param name="quantity">The amount.</param>
	/// <param name="kcal">The energy of a quick entry.</param>
	/// <param name="days">The days from now.</param>
	/// <returns>The body.</returns>
	private static object Entry(FoodSource source, Guid? referenceId, decimal quantity, decimal? kcal = null, int days = 0) => new
	{
		operationId = Guid.CreateVersion7(),
		recordedAtUtc = DateTimeOffset.UtcNow,
		source,
		referenceId,
		quantity,
		meal = "Lunch",
		consumedAtUtc = DateTimeOffset.UtcNow.AddDays(days),
		kcal,
	};

	/// <summary>
	/// Builds a replayable entry from the name of a source.
	/// </summary>
	/// <param name="source">The source name.</param>
	/// <param name="referenceId">The food or recipe.</param>
	/// <param name="quantity">The amount.</param>
	/// <param name="kcal">The energy of a quick entry.</param>
	/// <param name="days">The days from now.</param>
	/// <returns>The body.</returns>
	private static object Entry(string source, Guid? referenceId, decimal quantity, decimal? kcal = null, int days = 0) =>
		Entry(Enum.Parse<FoodSource>(source), referenceId, quantity, kcal, days);
	#endregion
}
