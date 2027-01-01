namespace Veyra.ApiService.Tests.Features.Catalog;

using System.Globalization;
using System.Net;
using Veyra.ApiService.Tests.Infrastructure;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.FoodTracking;
using Veyra.Application.Features.FoodTracking.CopyDay;
using Veyra.Application.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the bounds of input, the copy of a day and the protection of ingredients in use.
/// </summary>
/// <param name="server">The database server.</param>
[Collection(ApiGroup.Name)]
public sealed class InputBoundTests(PostgresServer server)
{
	#region Tests
	/// <summary>
	/// A quick entry beyond the possible, also far enough to overflow, and a page too far are refused.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task Bounds_Exceeded_AnswerBadRequest()
	{
		using var client = await CatalogApi.CreatePersonAsync(server.Api, "FoodTracking");

		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Post, "tracking/entries", QuickAdd(10_001, 1, DateTimeOffset.UtcNow));
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Post, "tracking/entries", QuickAdd(100, 501, DateTimeOffset.UtcNow));
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Post, "tracking/entries", QuickAdd(decimal.MaxValue, decimal.MaxValue, DateTimeOffset.UtcNow));
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Get, "ingredients?page=10001");
		await client.AssertFailsAsync(HttpStatusCode.BadRequest, null, HttpMethod.Get, "ingredients?page=2147483647");
	}

	/// <summary>
	/// Meals later in the day than now are not copied to today, and no day is copied into the future.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task CopyDay_LaterThanNow_IsSkippedAndCounted()
	{
		var clock = new TestClock();
		var api = server.CreateApi(clock);
		await using (api)
		{
			using var client = await CatalogApi.CreatePersonAsync(api, "FoodTracking");
			var today = DateOnly.FromDateTime(DateTime.UtcNow);
			var yesterday = new DateTimeOffset(today.AddDays(-1).ToDateTime(new TimeOnly(21, 0)), TimeSpan.Zero);
			await client.PostAsync<FoodEntryView>("tracking/entries", QuickAdd(100, 1, yesterday));
			clock.Now = new DateTimeOffset(today.ToDateTime(new TimeOnly(9, 0)), TimeSpan.Zero);
			var copy = new { operationId = Guid.CreateVersion7(), recordedAtUtc = clock.Now };

			var copied = await client.PostAsync<CopiedDayView>($"tracking/days/{Format(today)}/copies", copy);

			Assert.Equal((0, 1), (copied.Entries.Count, copied.SkippedCount));
			await client.AssertFailsAsync(HttpStatusCode.BadRequest, "Tracking.Entry.InFuture", HttpMethod.Post, $"tracking/days/{Format(today.AddDays(1))}/copies", new { operationId = Guid.CreateVersion7(), recordedAtUtc = clock.Now });
		}
	}

	/// <summary>
	/// The unit and the piece weight of an ingredient that a recipe uses cannot change.
	/// </summary>
	/// <returns>A task that completes with the check.</returns>
	[Fact]
	public async Task SaveIngredient_UsedByARecipe_KeepsItsMeasure()
	{
		using var staff = await CatalogApi.CreateStaffAsync(server.Api);
		var egg = (await staff.GetAsync<PageResult<IngredientRecordView>>("admin/catalog/ingredients?pageSize=100")).Items
			.First(item => string.Equals(item.Details.Name.En, "Egg", StringComparison.Ordinal));

		await staff.AssertFailsAsync(HttpStatusCode.Conflict, "Catalog.Ingredient.InUse", HttpMethod.Put, $"admin/catalog/ingredients/{egg.Id}", new { details = egg.Details with { GramsPerPiece = null }, expectedVersion = egg.Version });
		await staff.AssertFailsAsync(HttpStatusCode.Conflict, "Catalog.Ingredient.InUse", HttpMethod.Put, $"admin/catalog/ingredients/{egg.Id}", new { details = egg.Details with { Unit = Domain.Features.Catalog.MeasureUnit.Millilitre }, expectedVersion = egg.Version });
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds a quick entry.
	/// </summary>
	/// <param name="kcal">The energy.</param>
	/// <param name="protein">The protein.</param>
	/// <param name="consumedAtUtc">When it was eaten.</param>
	/// <returns>A quick-add entry without a food.</returns>
	private static object QuickAdd(decimal kcal, decimal protein, DateTimeOffset consumedAtUtc) => new
	{
		operationId = Guid.CreateVersion7(),
		recordedAtUtc = consumedAtUtc,
		source = "QuickAdd",
		quantity = 1,
		meal = "Dinner",
		consumedAtUtc,
		kcal,
		protein,
		name = "Test",
	};

	/// <summary>
	/// Writes a date as in a route.
	/// </summary>
	/// <param name="date">The date.</param>
	/// <returns>The text.</returns>
	private static string Format(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
	#endregion
}
