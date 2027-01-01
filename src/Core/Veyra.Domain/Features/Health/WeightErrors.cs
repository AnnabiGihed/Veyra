namespace Veyra.Domain.Features.Health;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Failures of weight entries.
/// </summary>
public static class WeightErrors
{
	#region Static Instances
	/// <summary>
	/// The weight entry does not exist.
	/// </summary>
	public static readonly Error NotFound = new("Health.Weight.NotFound", "The weight entry does not exist.");

	/// <summary>
	/// Log a weight first.
	/// </summary>
	public static readonly Error Missing = new("Health.Weight.Missing", "Log a weight first.");

	/// <summary>
	/// A weight was already typed for this date.
	/// </summary>
	public static readonly Error DateTaken = new("Health.Weight.DateTaken", "A weight was already typed for this date.");

	/// <summary>
	/// The weight must be between 30 and 300 kilograms.
	/// </summary>
	public static readonly Error ValueInvalid = new("Health.Weight.ValueInvalid", "The weight must be between 30 and 300 kilograms.");

	/// <summary>
	/// A weight cannot be measured in the future.
	/// </summary>
	public static readonly Error DateInFuture = new("Health.Weight.DateInFuture", "A weight cannot be measured in the future.");

	/// <summary>
	/// An imported weight needs a source identifier of at most 100 characters.
	/// </summary>
	public static readonly Error SourceIdInvalid = new("Health.Weight.SourceIdInvalid", "An imported weight needs a source identifier of at most 100 characters.");
	#endregion
}
