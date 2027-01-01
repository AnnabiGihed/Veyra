namespace Veyra.Domain.Features.FoodTracking;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the failures of food tracking.
/// </summary>
public static class FoodEntryErrors
{
	#region Static Instances
	/// <summary>
	/// The amount or values are out of range.
	/// </summary>
	public static readonly Error Invalid = new("Tracking.Entry.Invalid", "Give a meal, a positive amount and, for a quick entry, energy up to 10000 kilocalories and protein up to 500 grams.");

	/// <summary>
	/// The unit does not fit what is logged.
	/// </summary>
	public static readonly Error UnitInvalid = new("Tracking.Entry.UnitInvalid", "Use the unit of the food, or pieces for servings.");

	/// <summary>
	/// The moment lies in the future.
	/// </summary>
	public static readonly Error InFuture = new("Tracking.Entry.InFuture", "Only food already eaten can be logged.");

	/// <summary>
	/// The entry does not exist for this person.
	/// </summary>
	public static readonly Error NotFound = new("Tracking.Entry.NotFound", "The entry does not exist.");

	/// <summary>
	/// The entry changed since it was read.
	/// </summary>
	public static readonly Error VersionMismatch = new("Tracking.Entry.VersionMismatch", "The entry changed; read it again.");

	/// <summary>
	/// There is nothing to copy.
	/// </summary>
	public static readonly Error NothingToCopy = new("Tracking.Copy.Empty", "That day has no entries to copy.");
	#endregion
}
