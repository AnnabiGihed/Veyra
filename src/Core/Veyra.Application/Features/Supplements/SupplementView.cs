namespace Veyra.Application.Features.Supplements;

using Veyra.Domain.Features.Routines;
using Veyra.Domain.Features.Supplements;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : An item as the apps see it.
/// </summary>
/// <param name="Id">The identifier of the supplement or medication.</param>
/// <param name="Name">The name.</param>
/// <param name="Kind">Supplement or medicine.</param>
/// <param name="Origin">Who proposed it.</param>
/// <param name="DoseText">The dose as entered.</param>
/// <param name="Weekdays">The days it is taken.</param>
/// <param name="Times">The times of day.</param>
/// <param name="RemindersEnabled">Whether reminders are on.</param>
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
	int Version)
{
	#region Factory Methods
	/// <summary>
	/// Builds the view of an item.
	/// </summary>
	/// <param name="supplement">The item.</param>
	/// <returns>The view.</returns>
	public static SupplementView From(Supplement supplement)
	{
		ArgumentNullException.ThrowIfNull(supplement);
		return new(
			supplement.Id.Value,
			supplement.Name,
			supplement.Kind,
			supplement.Origin,
			supplement.DoseText,
			supplement.Weekdays.ToDays(),
			supplement.Times.ToList(),
			supplement.RemindersEnabled,
			supplement.Version);
	}
	#endregion
}
