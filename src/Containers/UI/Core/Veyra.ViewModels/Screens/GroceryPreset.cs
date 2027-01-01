namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : What a common product fills in besides its name. The person can change every value before adding it.
/// </summary>
/// <param name="Quantity">The usual quantity.</param>
/// <param name="Unit">The unit it is sold in.</param>
/// <param name="Aisle">Where the shop keeps it.</param>
/// <param name="Storage">Where the household keeps it.</param>
public sealed record GroceryPreset(decimal Quantity, QuantityUnit Unit, Aisle Aisle, StorageKind Storage)
{
	#region Factory Methods
	/// <summary>
	/// Describes a common product.
	/// </summary>
	/// <param name="grocery">The product.</param>
	/// <returns>Its usual values.</returns>
	public static GroceryPreset Of(CommonGrocery grocery) => grocery switch
	{
		CommonGrocery.Milk => new(1, QuantityUnit.Litre, Aisle.Dairy, StorageKind.Refrigerated),
		CommonGrocery.Bread => new(1, QuantityUnit.Piece, Aisle.Bakery, StorageKind.Ambient),
		CommonGrocery.Eggs => new(6, QuantityUnit.Piece, Aisle.Dairy, StorageKind.Refrigerated),
		CommonGrocery.Butter => new(250, QuantityUnit.Gram, Aisle.Dairy, StorageKind.Refrigerated),
		CommonGrocery.Cheese => new(200, QuantityUnit.Gram, Aisle.Dairy, StorageKind.Refrigerated),
		CommonGrocery.Yoghurt => new(4, QuantityUnit.Piece, Aisle.Dairy, StorageKind.Refrigerated),
		CommonGrocery.Chicken or CommonGrocery.MincedMeat => new(500, QuantityUnit.Gram, Aisle.Meat, StorageKind.Refrigerated),
		CommonGrocery.Fish => new(300, QuantityUnit.Gram, Aisle.Fish, StorageKind.Refrigerated),
		CommonGrocery.Potatoes => new(2, QuantityUnit.Kilogram, Aisle.Produce, StorageKind.Ambient),
		CommonGrocery.Tomatoes => new(500, QuantityUnit.Gram, Aisle.Produce, StorageKind.Ambient),
		CommonGrocery.Onions or CommonGrocery.Apples => new(1, QuantityUnit.Kilogram, Aisle.Produce, StorageKind.Ambient),
		CommonGrocery.Carrots => new(1, QuantityUnit.Kilogram, Aisle.Produce, StorageKind.Refrigerated),
		CommonGrocery.Salad => new(1, QuantityUnit.Piece, Aisle.Produce, StorageKind.Refrigerated),
		CommonGrocery.Bananas => new(6, QuantityUnit.Piece, Aisle.Produce, StorageKind.Ambient),
		CommonGrocery.Pasta or CommonGrocery.Coffee => new(500, QuantityUnit.Gram, Aisle.Pantry, StorageKind.Ambient),
		CommonGrocery.Rice => new(1, QuantityUnit.Kilogram, Aisle.Pantry, StorageKind.Ambient),
		CommonGrocery.Water => new(6, QuantityUnit.Litre, Aisle.Beverages, StorageKind.Ambient),
		CommonGrocery.FrozenVegetables => new(1, QuantityUnit.Kilogram, Aisle.Frozen, StorageKind.Frozen),
		_ => new(1, QuantityUnit.Piece, Aisle.Other, StorageKind.Ambient),
	};
	#endregion
}
