namespace Veyra.Domain.Tests.Features.Pantry;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies unit conversion, stored items and usable stock.
/// </summary>
public sealed class PantryRulesTests
{
	#region Tests
	/// <summary>
	/// Weights and pieces convert through the weight of a piece.
	/// </summary>
	[Fact]
	public void Convert_CompatibleUnits_Converts()
	{
		Assert.Equal(2000m, UnitConverter.Convert(2, QuantityUnit.Kilogram, QuantityUnit.Gram, null).Value);
		Assert.Equal(3m, UnitConverter.Convert(180, QuantityUnit.Gram, QuantityUnit.Piece, 60).Value);
	}

	/// <summary>
	/// Units of different kinds fail explicitly.
	/// </summary>
	[Fact]
	public void Convert_IncompatibleUnits_Fails()
	{
		var converted = UnitConverter.Convert(1, QuantityUnit.Litre, QuantityUnit.Gram, null);

		Assert.Equal(PantryErrors.UnitIncompatible, converted.Error);
		Assert.True(UnitConverter.Convert(1, QuantityUnit.Piece, QuantityUnit.Gram, null).IsFailure);
	}

	/// <summary>
	/// Stock is used earliest expiry first, and never after its last day.
	/// </summary>
	[Fact]
	public void Take_SeveralLots_UsesUsableStockOnly()
	{
		var day = new DateOnly(2027, 1, 10);
		var ingredient = Guid.CreateVersion7();
		var stock = new PantryStock(
		[
			new(ingredient, 100, QuantityUnit.Gram, day.AddDays(-1)),
			new(ingredient, 200, QuantityUnit.Gram, null),
			new(ingredient, 50, QuantityUnit.Gram, day),
		]);

		Assert.Equal(120, stock.Take(ingredient, 120, QuantityUnit.Gram, day, null));
		Assert.Equal(130, stock.Take(ingredient, 500, QuantityUnit.Gram, day, null));
	}

	/// <summary>
	/// Every change is kept, and more than is stored cannot be removed.
	/// </summary>
	[Fact]
	public void Adjust_BelowZero_IsRefused()
	{
		var now = new DateTimeOffset(2027, 1, 10, 8, 0, 0, TimeSpan.Zero);
		var details = new PantryItemDetails(null, "Flour", 100, QuantityUnit.Gram, null, StorageKind.Ambient);
		var item = PantryItem.Create(AccountId.New(), details, AdjustmentReason.Bought, now).Value;

		Assert.True(item.Adjust(-40, AdjustmentReason.Used, now).IsSuccess);
		Assert.True(item.Adjust(-100, AdjustmentReason.Used, now).IsFailure);
		Assert.Equal((60m, 2), (item.Quantity, item.Adjustments.Count));
	}
	#endregion
}
