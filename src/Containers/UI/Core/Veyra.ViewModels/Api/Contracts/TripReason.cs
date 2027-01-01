namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says why a trip is suggested for a day and time.
/// </summary>
public enum TripReason
{
	/// <summary>
	/// It is the person's usual shopping day.
	/// </summary>
	PreferredDay = 0,

	/// <summary>
	/// Food that spoils is needed soon.
	/// </summary>
	BeforePerishableUse = 1,

	/// <summary>
	/// The store is closed at the usual time.
	/// </summary>
	StoreClosed = 2,

	/// <summary>
	/// It fits after work.
	/// </summary>
	AfterWork = 3,

	/// <summary>
	/// It fits the opening hours of the store.
	/// </summary>
	OpeningHours = 4,

	/// <summary>
	/// It fits before work.
	/// </summary>
	BeforeWork = 5,
}
