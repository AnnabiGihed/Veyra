namespace Veyra.Domain.Features.Pantry;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the errors of the pantry.
/// </summary>
public static class PantryErrors
{
	#region Static Instances
	/// <summary>
	/// The item does not exist for this account.
	/// </summary>
	public static readonly Error NotFound = new("Pantry.Item.NotFound", "The pantry item does not exist.");

	/// <summary>
	/// The item has no single identity or values outside the limits.
	/// </summary>
	public static readonly Error Invalid = new("Pantry.Item.Invalid", "Name one ingredient or one product, with a quantity within the limits.");

	/// <summary>
	/// The item changed since it was read.
	/// </summary>
	public static readonly Error VersionMismatch = new("Pantry.Item.VersionMismatch", "The pantry item changed. Read it again.");

	/// <summary>
	/// The change does not fit its reason.
	/// </summary>
	public static readonly Error AdjustmentInvalid = new("Pantry.Item.AdjustmentInvalid", "Bought adds, used and discarded remove, and a change cannot be zero.");

	/// <summary>
	/// More would leave than is stored.
	/// </summary>
	public static readonly Error NotEnoughStock = new("Pantry.Item.NotEnoughStock", "The pantry does not hold that much.");

	/// <summary>
	/// The ingredient is not in the catalogue.
	/// </summary>
	public static readonly Error IngredientUnknown = new("Pantry.Item.IngredientUnknown", "The ingredient does not exist.");

	/// <summary>
	/// Two units do not convert into each other.
	/// </summary>
	public static readonly Error UnitIncompatible = new("Pantry.Unit.Incompatible", "These units cannot be converted into each other.");
	#endregion
}
