namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A planned dose with what happened to it.
/// </summary>
/// <param name="SupplementId">The item.</param>
/// <param name="Name">What the supplement is called.</param>
/// <param name="Kind">Supplement or medicine.</param>
/// <param name="DoseText">The dose as entered.</param>
/// <param name="Slot">The time.</param>
/// <param name="Status">What happened to the dose, or <see langword="null"/> while nothing is recorded.</param>
public sealed record PlannedDoseView(
	Guid SupplementId,
	string Name,
	SupplementKind Kind,
	string DoseText,
	TimeOnly Slot,
	DoseStatus? Status);
