namespace Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names why an observation is held back.
/// </summary>
public enum QuarantineReason
{
	/// <summary>
	/// Price out of range.
	/// </summary>
	PriceOutOfRange = 0,

	/// <summary>
	/// Currency not euro.
	/// </summary>
	CurrencyNotEuro = 1,

	/// <summary>
	/// Unknown barcode.
	/// </summary>
	UnknownBarcode = 2,

	/// <summary>
	/// Observed in future.
	/// </summary>
	ObservedInFuture = 3,

	/// <summary>
	/// Too old.
	/// </summary>
	TooOld = 4,

	/// <summary>
	/// Price jump.
	/// </summary>
	PriceJump = 5,

	/// <summary>
	/// Invalid promotion.
	/// </summary>
	InvalidPromotion = 6,
}
