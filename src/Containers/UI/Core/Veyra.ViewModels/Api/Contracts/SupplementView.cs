namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : An item as the apps see it.
/// </summary>
/// <param name="Id">The identifier of the supplement or medication.</param>
/// <param name="Name">What it is called.</param>
/// <param name="Kind">Supplement or medicine.</param>
/// <param name="Origin">Who proposed it.</param>
/// <param name="DoseText">The dose as entered.</param>
/// <param name="Weekdays">The days it is taken.</param>
/// <param name="Times">The times of day.</param>
/// <param name="RemindersEnabled">Whether the phone reminds at those times.</param>
/// <param name="Version">The version for the next change.</param>
public sealed record SupplementView(
	Guid Id,
	string Name,
	SupplementKind Kind,
	SupplementOrigin Origin,
	string DoseText,
	IReadOnlyList<DayOfWeek> Weekdays,
	IReadOnlyList<TimeOnly> Times,
	bool RemindersEnabled,
	int Version);
