namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a change of a stored amount.
/// </summary>
/// <param name="Delta">The change; negative to remove.</param>
/// <param name="Reason">Why the amount changes.</param>
public sealed record AdjustPantryItemRequest(
	decimal Delta,
	AdjustmentReason Reason);
