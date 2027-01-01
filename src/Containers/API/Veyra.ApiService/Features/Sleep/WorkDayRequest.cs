namespace Veyra.ApiService.Features.Sleep;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the usual work of one weekday.
/// </summary>
public sealed record WorkDayRequest
{
	#region Properties
	/// <summary>
	/// Gets the weekday.
	/// </summary>
	[Required]
	public required DayOfWeek Day { get; init; }

	/// <summary>
	/// Gets where the person works.
	/// </summary>
	[Required]
	public required WorkLocation Location { get; init; }

	/// <summary>
	/// Gets the local start of work.
	/// </summary>
	public TimeOnly? Start { get; init; }

	/// <summary>
	/// Gets the local end of work.
	/// </summary>
	public TimeOnly? End { get; init; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the hours.
	/// </summary>
	/// <returns>The value; call it only after model validation, which guarantees the required values.</returns>
	public WorkHours ToHours() => new(Day, Location, Start, End);
	#endregion
}
