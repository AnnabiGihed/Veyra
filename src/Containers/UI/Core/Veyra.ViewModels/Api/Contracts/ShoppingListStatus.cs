namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says where the trip of a list stands.
/// </summary>
public enum ShoppingListStatus
{
	/// <summary>
	/// Still being shopped.
	/// </summary>
	Open = 0,

	/// <summary>
	/// The trip was done.
	/// </summary>
	Done = 1,

	/// <summary>
	/// The trip was not made.
	/// </summary>
	Skipped = 2,
}
