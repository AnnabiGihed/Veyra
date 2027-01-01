namespace Veyra.ApiService.Features.Activity;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a changed slot.
/// </summary>
public sealed record UpdateActivityPlanRequest
{
	#region Properties
	/// <summary>
	/// Gets the slot.
	/// </summary>
	[Required]
	public required ActivitySlotRequest Slot { get; init; }

	/// <summary>
	/// Gets the version that was read.
	/// </summary>
	[Required]
	public required int ExpectedVersion { get; init; }
	#endregion
}
