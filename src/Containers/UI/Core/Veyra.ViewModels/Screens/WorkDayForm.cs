namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds whether a weekday is worked and, only when it differs from the usual work day, its own hours.
/// </summary>
public sealed class WorkDayForm
{
	#region Properties
	/// <summary>
	/// Gets the weekday.
	/// </summary>
	public required DayOfWeek Day { get; init; }

	/// <summary>
	/// Gets or sets a value indicating whether the person works on this day.
	/// </summary>
	public bool IsWorked { get; set; }

	/// <summary>
	/// Gets a value indicating whether the day has hours of its own instead of the usual ones.
	/// </summary>
	public bool HasOwnHours { get; private set; }

	/// <summary>
	/// Gets or sets where the person works; used only while the day has its own hours.
	/// </summary>
	public WorkLocation Location { get; set; }

	/// <summary>
	/// Gets or sets when work starts; used only while the day has its own hours.
	/// </summary>
	public TimeOnly? Start { get; set; }

	/// <summary>
	/// Gets or sets when work ends; used only while the day has its own hours.
	/// </summary>
	public TimeOnly? End { get; set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the day hours of its own, which later changes of the usual hours leave alone.
	/// </summary>
	/// <param name="hours">The hours to start from.</param>
	public void UseOwnHours(WorkHours hours)
	{
		ArgumentNullException.ThrowIfNull(hours);
		HasOwnHours = true;
		Location = hours.Location;
		Start = hours.Start;
		End = hours.End;
	}

	/// <summary>
	/// Makes the day follow the usual hours again.
	/// </summary>
	public void UseUsualHours() => HasOwnHours = false;
	#endregion
}
