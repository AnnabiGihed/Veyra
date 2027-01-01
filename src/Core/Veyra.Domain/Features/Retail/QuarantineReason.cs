namespace Veyra.Domain.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says why an observation was held back.
/// </summary>
public enum QuarantineReason
{
	/// <summary>
	/// The price is zero, negative or above the limit.
	/// </summary>
	PriceOutOfRange = 0,

	/// <summary>
	/// The currency is not the euro.
	/// </summary>
	CurrencyNotEuro = 1,

	/// <summary>
	/// No product has the barcode.
	/// </summary>
	UnknownBarcode = 2,

	/// <summary>
	/// The observation lies in the future.
	/// </summary>
	ObservedInFuture = 3,

	/// <summary>
	/// The observation is too old to use.
	/// </summary>
	TooOld = 4,

	/// <summary>
	/// The price differs too much from the last accepted one.
	/// </summary>
	PriceJump = 5,

	/// <summary>
	/// The promotion cannot be true next to the shelf price.
	/// </summary>
	InvalidPromotion = 6,
}
