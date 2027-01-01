namespace Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the daily intake the planner aims for.
/// </summary>
/// <param name="Kcal">Energy, when known.</param>
/// <param name="ProteinGrams">Protein, when known.</param>
public sealed record DailyNutritionGoal(int? Kcal, int? ProteinGrams)
{
	#region Static Instances
	/// <summary>
	/// Gets the goal of a person without a target.
	/// </summary>
	public static DailyNutritionGoal None { get; } = new(null, null);
	#endregion
}
