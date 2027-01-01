namespace Veyra.Domain.Features.Health;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Failures of health check-ins.
/// </summary>
public static class CheckInErrors
{
	#region Static Instances
	/// <summary>
	/// The interval must be between 1 and 24 months.
	/// </summary>
	public static readonly Error IntervalInvalid = new("Health.CheckIn.IntervalInvalid", "The interval must be between 1 and 24 months.");

	/// <summary>
	/// A planned answer needs a date, and notes are at most 10 lines of 200 characters.
	/// </summary>
	public static readonly Error AnswerInvalid = new("Health.CheckIn.AnswerInvalid", "A planned answer needs a date, and notes are at most 10 lines of 200 characters.");
	#endregion
}
