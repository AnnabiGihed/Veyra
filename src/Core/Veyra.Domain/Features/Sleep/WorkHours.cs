namespace Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes the usual work of one weekday.
/// </summary>
/// <param name="Day">The weekday.</param>
/// <param name="Location">Where the person works.</param>
/// <param name="Start">The local start of work; required unless the location is <see cref="WorkLocation.None"/>.</param>
/// <param name="End">The local end of work on the same day; required unless the location is <see cref="WorkLocation.None"/>.</param>
public sealed record WorkHours(DayOfWeek Day, WorkLocation Location, TimeOnly? Start, TimeOnly? End)
{
	#region Public Methods
	/// <summary>
	/// Checks that a working day has a start and a later end. Work past midnight is not supported.
	/// </summary>
	/// <returns><see langword="true"/> when the hours are usable.</returns>
	public bool IsValid() =>
		Enum.IsDefined(Day)
		&& Enum.IsDefined(Location)
		&& (Location == WorkLocation.None || (Start is { } start && End is { } end && start < end));
	#endregion
}
