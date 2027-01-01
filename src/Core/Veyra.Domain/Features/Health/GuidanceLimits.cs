namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The numeric limits professional guidance puts on targets.
/// </summary>
/// <param name="MinKcal">The lowest intake, if named.</param>
/// <param name="MaxKcal">The highest intake, if named.</param>
/// <param name="MinProteinGrams">The lowest protein, if named.</param>
/// <param name="MaxWaterMl">The most water, if named.</param>
public sealed record GuidanceLimits(int? MinKcal, int? MaxKcal, int? MinProteinGrams, int? MaxWaterMl)
{
	#region Static Instances
	/// <summary>
	/// Gets the limits that limit nothing.
	/// </summary>
	public static GuidanceLimits None { get; } = new(null, null, null, null);
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Gets a value indicating whether no limit is named.
	/// </summary>
	public bool IsEmpty => this == None;

	/// <summary>
	/// Combines two sets; the stricter value of each limit wins.
	/// </summary>
	/// <param name="other">The other set.</param>
	/// <returns>The combined set.</returns>
	public GuidanceLimits Combine(GuidanceLimits other)
	{
		ArgumentNullException.ThrowIfNull(other);
		return new(
			Larger(MinKcal, other.MinKcal),
			Smaller(MaxKcal, other.MaxKcal),
			Larger(MinProteinGrams, other.MinProteinGrams),
			Smaller(MaxWaterMl, other.MaxWaterMl));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Takes the larger of the named values.
	/// </summary>
	/// <param name="first">The first value.</param>
	/// <param name="second">The second value.</param>
	/// <returns>The larger one, or the only one.</returns>
	private static int? Larger(int? first, int? second) => first is null || second > first ? second : first;

	/// <summary>
	/// Takes the smaller of the named values.
	/// </summary>
	/// <param name="first">The first value.</param>
	/// <param name="second">The second value.</param>
	/// <returns>The smaller one, or the only one.</returns>
	private static int? Smaller(int? first, int? second) => first is null || second < first ? second : first;
	#endregion
}
