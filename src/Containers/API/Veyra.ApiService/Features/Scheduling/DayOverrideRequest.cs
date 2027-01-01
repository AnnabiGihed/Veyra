namespace Veyra.ApiService.Features.Scheduling;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries what differs on a date.
/// </summary>
public sealed record DayOverrideRequest
{
	#region Properties
	/// <summary>
	/// Gets what differs.
	/// </summary>
	[Required]
	public required DayOverrideKind Kind { get; init; }

	/// <summary>
	/// Gets the start of work.
	/// </summary>
	public TimeOnly? StartTime { get; init; }

	/// <summary>
	/// Gets the extra commute of a disruption.
	/// </summary>
	public int? ExtraCommuteMinutes { get; init; }
	#endregion
}
