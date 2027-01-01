namespace Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says where the trip of a list stands.
/// </summary>
public enum ShoppingListStatus
{
	/// <summary>
	/// Still to shop.
	/// </summary>
	Open = 0,

	/// <summary>
	/// Shopped.
	/// </summary>
	Done = 1,

	/// <summary>
	/// Not shopped.
	/// </summary>
	Skipped = 2,
}
