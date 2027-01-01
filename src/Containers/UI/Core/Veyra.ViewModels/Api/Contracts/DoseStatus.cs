namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the dose status of the API contract.
/// </summary>
public enum DoseStatus
{
	/// <summary>
	/// The dose was taken.
	/// </summary>
	Taken = 0,

	/// <summary>
	/// The dose was deliberately not taken.
	/// </summary>
	Skipped = 1,
}
