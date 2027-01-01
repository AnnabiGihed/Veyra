namespace Veyra.Domain.Features.Sleep;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the expected failures of the sleep profile.
/// </summary>
public static class SleepProfileErrors
{
	#region Static Instances
	/// <summary>
	/// The account has not saved a profile yet.
	/// </summary>
	public static readonly Error NotFound = new("Sleep.Profile.NotFound", "Save your sleep profile first.");

	/// <summary>
	/// The profile was changed since it was read.
	/// </summary>
	public static readonly Error VersionMismatch = new("Sleep.Profile.VersionMismatch", "The profile changed in the meantime. Load it again and retry.");

	/// <summary>
	/// The weekdays are not the seven days of the week.
	/// </summary>
	public static readonly Error DaysInvalid = new("Sleep.Profile.DaysInvalid", "Describe each of the seven weekdays once.");

	/// <summary>
	/// A working day has no usable hours.
	/// </summary>
	public static readonly Error WorkHoursInvalid = new("Sleep.Profile.WorkHoursInvalid", "A working day needs a start and a later end on the same day.");

	/// <summary>
	/// A number is outside its input limit.
	/// </summary>
	public static readonly Error OutOfRange = new("Sleep.Profile.OutOfRange", "A duration is outside the accepted range.");
	#endregion
}
