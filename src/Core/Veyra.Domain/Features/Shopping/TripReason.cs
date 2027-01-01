namespace Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says why a trip is suggested for a day and time.
/// </summary>
public enum TripReason
{
	/// <summary>
	/// The usual shopping day.
	/// </summary>
	PreferredDay = 0,

	/// <summary>
	/// Food that spoils is needed earlier.
	/// </summary>
	BeforePerishableUse = 1,

	/// <summary>
	/// The stores are closed, or it is too late, on the wanted day.
	/// </summary>
	StoreClosed = 2,

	/// <summary>
	/// Moved to after work.
	/// </summary>
	AfterWork = 3,

	/// <summary>
	/// Moved within the opening hours.
	/// </summary>
	OpeningHours = 4,

	/// <summary>
	/// Work leaves no time later that day, so the trip is before it.
	/// </summary>
	BeforeWork = 5,
}
