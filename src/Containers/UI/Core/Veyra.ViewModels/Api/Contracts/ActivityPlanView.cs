namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A weekly slot as the apps see it.
/// </summary>
/// <param name="Id">The identifier of the weekly activity slot.</param>
/// <param name="Slot">When the activity takes place in the week and what it is.</param>
/// <param name="Version">The version for the next change.</param>
/// <param name="RescheduledFrom">The day of the occurrence moved last, or <see langword="null"/> when none was moved.</param>
/// <param name="RescheduledTo">The day that occurrence was moved to; the weekly slot itself stays where it is.</param>
public sealed record ActivityPlanView(
	Guid Id,
	ActivitySlot Slot,
	int Version,
	DateOnly? RescheduledFrom = null,
	DateOnly? RescheduledTo = null);
