namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Says why a stored quantity changed.
/// </summary>
public enum AdjustmentReason
{
	/// <summary>
	/// Stock added by shopping.
	/// </summary>
	Bought = 0,

	/// <summary>
	/// Stock eaten or cooked.
	/// </summary>
	Used = 1,

	/// <summary>
	/// Stock thrown away.
	/// </summary>
	Discarded = 2,

	/// <summary>
	/// The quantity was wrong and is set right.
	/// </summary>
	Corrected = 3,

	/// <summary>
	/// Stock reserved or taken by the meal plan.
	/// </summary>
	Planned = 4,
}
