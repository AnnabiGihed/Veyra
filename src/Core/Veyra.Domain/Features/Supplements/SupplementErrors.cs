namespace Veyra.Domain.Features.Supplements;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Failures of supplements.
/// </summary>
public static class SupplementErrors
{
	#region Static Instances
	/// <summary>
	/// The item does not exist.
	/// </summary>
	public static readonly Error NotFound = new("Supplement.NotFound", "The item does not exist.");

	/// <summary>
	/// Check the name, the dose text, the weekdays and the times.
	/// </summary>
	public static readonly Error Invalid = new("Supplement.Invalid", "Check the name, the dose text, the weekdays and the times.");

	/// <summary>
	/// The item changed since it was read.
	/// </summary>
	public static readonly Error VersionMismatch = new("Supplement.VersionMismatch", "The item changed since it was read.");

	/// <summary>
	/// No dose is planned at this date and time.
	/// </summary>
	public static readonly Error DoseNotPlanned = new("Supplement.Dose.NotPlanned", "No dose is planned at this date and time.");
	#endregion
}
