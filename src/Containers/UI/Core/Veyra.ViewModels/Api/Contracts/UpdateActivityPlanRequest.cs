namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a changed slot.
/// </summary>
/// <param name="Slot">The new day, time and sport of the plan.</param>
/// <param name="ExpectedVersion">The version that was read.</param>
public sealed record UpdateActivityPlanRequest(
	ActivitySlotRequest Slot,
	int ExpectedVersion);
