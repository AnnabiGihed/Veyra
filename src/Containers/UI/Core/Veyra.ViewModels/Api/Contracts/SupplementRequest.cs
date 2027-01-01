namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a supplement or medicine as entered.
/// </summary>
/// <param name="Name">What it is called.</param>
/// <param name="Kind">Whether it is a supplement or a medicine.</param>
/// <param name="Origin">Who proposed it.</param>
/// <param name="DoseText">The dose as entered.</param>
/// <param name="Weekdays">The days.</param>
/// <param name="Times">The times of day it is taken, in the home time zone.</param>
/// <param name="RemindersEnabled">Whether the phone reminds at those times.</param>
public sealed record SupplementRequest(
	string Name,
	SupplementKind Kind,
	SupplementOrigin Origin,
	string? DoseText,
	IReadOnlyList<DayOfWeek> Weekdays,
	IReadOnlyList<TimeOnly> Times,
	bool RemindersEnabled);
