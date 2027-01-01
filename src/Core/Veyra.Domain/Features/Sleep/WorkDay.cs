namespace Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the usual work of one weekday as a row that the sleep profile owns.
/// </summary>
public sealed class WorkDay
{
	#region Properties
	/// <summary>
	/// Gets the weekday.
	/// </summary>
	public DayOfWeek Day { get; private set; }

	/// <summary>
	/// Gets where the person works.
	/// </summary>
	public WorkLocation Location { get; private set; }

	/// <summary>
	/// Gets the local start of work, or <see langword="null"/> on a day off.
	/// </summary>
	public TimeOnly? Start { get; private set; }

	/// <summary>
	/// Gets the local end of work, or <see langword="null"/> on a day off.
	/// </summary>
	public TimeOnly? End { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="WorkDay"/> class for the persistence layer.
	/// </summary>
	private WorkDay()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="WorkDay"/> class.
	/// </summary>
	/// <param name="day">The weekday.</param>
	internal WorkDay(DayOfWeek day) => Day = day;
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Takes over the hours of the weekday. A day off keeps no times.
	/// </summary>
	/// <param name="hours">The hours of the same weekday.</param>
	internal void Apply(WorkHours hours)
	{
		var works = hours.Location != WorkLocation.None;
		Location = hours.Location;
		Start = works ? hours.Start : null;
		End = works ? hours.End : null;
	}

	/// <summary>
	/// Gives the hours as a value.
	/// </summary>
	/// <returns>The hours.</returns>
	internal WorkHours ToHours() => new(Day, Location, Start, End);
	#endregion
}
