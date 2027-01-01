namespace Veyra.ApiService.Features.Activity;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the end of a pause.
/// </summary>
public sealed record EndPauseRequest
{
	#region Properties
	/// <summary>
	/// Gets the last paused day.
	/// </summary>
	[Required]
	public required DateOnly LastDay { get; init; }
	#endregion
}
