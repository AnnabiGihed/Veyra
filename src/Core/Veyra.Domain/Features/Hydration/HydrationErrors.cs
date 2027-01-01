namespace Veyra.Domain.Features.Hydration;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Failures of hydration.
/// </summary>
public static class HydrationErrors
{
	#region Static Instances
	/// <summary>
	/// The drink does not exist.
	/// </summary>
	public static readonly Error EntryNotFound = new("Hydration.Entry.NotFound", "The drink does not exist.");

	/// <summary>
	/// A drink holds between 10 and 3000 millilitres.
	/// </summary>
	public static readonly Error AmountInvalid = new("Hydration.Entry.AmountInvalid", "A drink holds between 10 and 3000 millilitres.");

	/// <summary>
	/// A drink cannot be logged in the future.
	/// </summary>
	public static readonly Error TimeInFuture = new("Hydration.Entry.TimeInFuture", "A drink cannot be logged in the future.");

	/// <summary>
	/// Set a water target or confirm a nutrition target first.
	/// </summary>
	public static readonly Error TargetMissing = new("Hydration.Target.Missing", "Set a water target or confirm a nutrition target first.");

	/// <summary>
	/// Check the target, the quick amounts, the hours and the number of reminders.
	/// </summary>
	public static readonly Error SettingsInvalid = new("Hydration.Settings.Invalid", "Check the target, the quick amounts, the hours and the number of reminders.");

	/// <summary>
	/// The settings changed since they were read.
	/// </summary>
	public static readonly Error VersionMismatch = new("Hydration.Settings.VersionMismatch", "The settings changed since they were read.");
	#endregion
}
