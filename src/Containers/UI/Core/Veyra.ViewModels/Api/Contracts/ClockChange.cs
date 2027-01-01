namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says whether a clock change affected a local time. Values are stored in plans, so new ones are only
///               appended.
/// </summary>
public enum ClockChange
{
	/// <summary>
	/// The clock runs normally that night.
	/// </summary>
	None = 0,

	/// <summary>
	/// A clock time is skipped, as when summer time starts.
	/// </summary>
	Skipped = 1,

	/// <summary>
	/// A clock time happens twice, as when summer time ends.
	/// </summary>
	Repeated = 2,
}
