namespace Veyra.ApiService.Features.Pantry;

using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a change of a stored amount.
/// </summary>
public sealed record AdjustPantryItemRequest
{
	#region Properties
	/// <summary>
	/// Gets the change; negative to remove.
	/// </summary>
	public required decimal Delta { get; init; }

	/// <summary>
	/// Gets why the amount changes.
	/// </summary>
	public required AdjustmentReason Reason { get; init; }
	#endregion
}
