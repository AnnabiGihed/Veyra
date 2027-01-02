namespace Veyra.ApiService.Features.Activity;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Carries a changed gym routine.
/// </summary>
public sealed record UpdateGymRoutineRequest
{
	#region Properties
	/// <summary>
	/// Gets the new content.
	/// </summary>
	[Required]
	public required GymRoutineRequest Routine { get; init; }

	/// <summary>
	/// Gets the version that was read.
	/// </summary>
	[Required]
	public required int ExpectedVersion { get; init; }
	#endregion
}
