namespace Veyra.Domain.Tests.Features.FoodTracking;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.FoodTracking;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the quantity cap of food entries.
/// </summary>
public sealed class FoodEntryTests
{
	#region Quantity Tests
	/// <summary>
	/// Verifies the quantity limits when an entry is made.
	/// </summary>
	/// <param name="quantity">The quantity.</param>
	/// <param name="isValid">True when accepted.</param>
	[Theory]
	[InlineData(0, false)]
	[InlineData(1, true)]
	[InlineData(10000, true)]
	[InlineData(10001, false)]
	public void Create_Quantity_IsCapped(int quantity, bool isValid) =>
		Assert.Equal(isValid, Create(quantity).IsSuccess);

	/// <summary>
	/// Verifies the cap when the quantity changes.
	/// </summary>
	[Fact]
	public void ChangeQuantity_AboveCap_IsRefused()
	{
		var entry = Create(1).Value;

		var changed = entry.ChangeQuantity(FoodEntry.MaximumQuantity + 1);

		Assert.Equal(FoodEntryErrors.Invalid, changed.Error);
		Assert.Equal(1, entry.Consumption.Quantity);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Records an amount of a food.
	/// </summary>
	/// <param name="quantity">The quantity.</param>
	/// <returns>The outcome.</returns>
	private static Pivot.Framework.Domain.Shared.Result<FoodEntry> Create(int quantity) => FoodEntry.Create(
		AccountId.New(),
		new FoodSnapshot(FoodSource.QuickAdd, null, "Soup", MeasureUnit.Gram, Nutrients.Zero),
		new Consumption(new DateOnly(2027, 1, 11), DateTimeOffset.UnixEpoch, MealKind.Lunch, quantity));
	#endregion
}
