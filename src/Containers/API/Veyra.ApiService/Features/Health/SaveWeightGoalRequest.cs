namespace Veyra.ApiService.Features.Health;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a weight goal.
/// </summary>
public sealed record SaveWeightGoalRequest
{
	#region Properties
	/// <summary>
	/// Gets the direction.
	/// </summary>
	[Required]
	public required WeightGoalKind Kind { get; init; }

	/// <summary>
	/// Gets the wanted weight.
	/// </summary>
	public decimal? TargetWeightKg { get; init; }

	/// <summary>
	/// Gets the wanted date.
	/// </summary>
	public DateOnly? TargetDate { get; init; }
	#endregion
}
