namespace Veyra.Domain.Features.Sleep;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the expected failures of sleep logs.
/// </summary>
public static class SleepLogErrors
{
	#region Static Instances
	/// <summary>
	/// The account has no such log.
	/// </summary>
	public static readonly Error NotFound = new("Sleep.Log.NotFound", "The sleep log does not exist.");

	/// <summary>
	/// A manual log exists for the wake date.
	/// </summary>
	public static readonly Error DateTaken = new("Sleep.Log.DateTaken", "You already logged the night of this date.");

	/// <summary>
	/// The night is too short or too long.
	/// </summary>
	public static readonly Error DurationInvalid = new("Sleep.Log.DurationInvalid", "A night lasts between 30 minutes and 18 hours.");

	/// <summary>
	/// The rating is outside its range.
	/// </summary>
	public static readonly Error QualityInvalid = new("Sleep.Log.QualityInvalid", "The quality is a number from 1 to 5.");

	/// <summary>
	/// The source and its identifier do not agree.
	/// </summary>
	public static readonly Error SourceInvalid = new("Sleep.Log.SourceInvalid", "An imported night needs the identifier of its source record; a manual one has none.");
	#endregion
}
