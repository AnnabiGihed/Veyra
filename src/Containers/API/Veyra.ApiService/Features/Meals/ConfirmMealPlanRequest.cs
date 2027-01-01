namespace Veyra.ApiService.Features.Meals;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Confirms a proposal.
/// </summary>
public sealed record ConfirmMealPlanRequest
{
	#region Properties
	/// <summary>
	/// Gets the version of the proposal that was read.
	/// </summary>
	[Required]
	public required int ExpectedVersion { get; init; }
	#endregion
}
