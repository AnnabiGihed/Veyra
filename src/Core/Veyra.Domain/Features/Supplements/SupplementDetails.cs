namespace Veyra.Domain.Features.Supplements;

using System;
using System.Collections.Generic;
using Veyra.Domain.Features.Routines;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : What a person enters about an item. The dose text is kept exactly and never interpreted.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Kind">Supplement or medicine.</param>
/// <param name="Origin">Who proposed it.</param>
/// <param name="DoseText">The dose as entered.</param>
/// <param name="Weekdays">The days it is taken.</param>
/// <param name="Times">The times of day.</param>
/// <param name="RemindersEnabled">Whether reminders are on.</param>
public sealed record SupplementDetails(
	string Name,
	SupplementKind Kind,
	SupplementOrigin Origin,
	string DoseText,
	Weekdays Weekdays,
	IReadOnlyList<TimeOnly> Times,
	bool RemindersEnabled);
