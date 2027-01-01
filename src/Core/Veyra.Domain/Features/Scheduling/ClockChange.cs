namespace Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says whether a clock change affected a local time. Values are stored in plans, so new ones are only
///               appended.
/// </summary>
public enum ClockChange
{
	/// <summary>
	/// The local time exists once.
	/// </summary>
	None = 0,

	/// <summary>
	/// The local time does not exist; the clock skips it in spring.
	/// </summary>
	Skipped = 1,

	/// <summary>
	/// The local time occurs twice in autumn.
	/// </summary>
	Repeated = 2,
}
