namespace Veyra.Application.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives what the planned meals of a window need.
/// </summary>
/// <param name="Mark">The meal plan revisions read.</param>
/// <param name="Entries">The needs.</param>
public sealed record MealDemand(string Mark, IReadOnlyList<DemandEntry> Entries)
{
	#region Static Instances
	/// <summary>
	/// Gets the demand of no meals.
	/// </summary>
	public static MealDemand None { get; } = new(string.Empty, []);
	#endregion
}
