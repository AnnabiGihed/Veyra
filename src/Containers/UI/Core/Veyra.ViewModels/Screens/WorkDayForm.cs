namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the editable work hours of one weekday.
/// </summary>
public sealed class WorkDayForm
{
	#region Properties
	/// <summary>
	/// Gets the weekday.
	/// </summary>
	public required DayOfWeek Day { get; init; }

	/// <summary>
	/// Gets or sets where the person works.
	/// </summary>
	public WorkLocation Location { get; set; }

	/// <summary>
	/// Gets or sets when work starts.
	/// </summary>
	public TimeOnly? Start { get; set; }

	/// <summary>
	/// Gets or sets when work ends.
	/// </summary>
	public TimeOnly? End { get; set; }
	#endregion
}
