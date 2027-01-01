namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A nutrition target as the apps see it.
/// </summary>
/// <param name="Id">The identifier of the nutrition target.</param>
/// <param name="EffectiveDate">The date it counts from.</param>
/// <param name="Kcal">The energy per day.</param>
/// <param name="ProteinGrams">The protein per day.</param>
/// <param name="WaterMl">The water per day.</param>
/// <param name="Origin">What determined it.</param>
/// <param name="Status">The state.</param>
/// <param name="PolicyVersion">The policy used.</param>
/// <param name="IsReviewed">Whether that policy was approved.</param>
/// <param name="Reasons">The reason codes.</param>
public sealed record TargetView(
	Guid Id,
	DateOnly EffectiveDate,
	int Kcal,
	int ProteinGrams,
	int WaterMl,
	TargetOrigin Origin,
	TargetStatus Status,
	string PolicyVersion,
	bool IsReviewed,
	IReadOnlyList<TargetReason> Reasons)
{
	#region Factory Methods
	/// <summary>
	/// Builds the view of a target.
	/// </summary>
	/// <param name="target">The target.</param>
	/// <returns>The view.</returns>
	public static TargetView From(NutritionTarget target) => new(
		target.Id.Value,
		target.EffectiveDate,
		target.Kcal,
		target.ProteinGrams,
		target.WaterMl,
		target.Origin,
		target.Status,
		target.PolicyVersion,
		target.IsReviewed,
		target.Reasons.ToList());
	#endregion
}
