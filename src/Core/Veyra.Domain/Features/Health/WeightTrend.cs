namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Smooths daily weights so that one odd day does not steer a decision.
/// </summary>
public static class WeightTrend
{
	#region Public Methods
	/// <summary>
	/// Calculates the trend. A date with several values uses the typed one, otherwise the last one given.
	/// </summary>
	/// <param name="entries">The entries.</param>
	/// <param name="policy">The numbers.</param>
	/// <returns>The points in date order.</returns>
	public static IReadOnlyList<WeightTrendPoint> Calculate(IEnumerable<WeightEntry> entries, HealthPolicy policy)
	{
		ArgumentNullException.ThrowIfNull(policy);
		List<WeightTrendPoint> points = [];
		var days = entries.GroupBy(entry => entry.Date).OrderBy(day => day.Key);
		foreach (var day in days)
		{
			var weight = (day.LastOrDefault(entry => entry.Source == MeasurementSource.Manual) ?? day.Last()).WeightKg;
			var trend = points.Count == 0 ? weight : points[^1].TrendKg + (policy.TrendAlpha * (weight - points[^1].TrendKg));
			points.Add(new WeightTrendPoint(day.Key, weight, decimal.Round(trend, 2)));
		}

		return points;
	}
	#endregion
}
