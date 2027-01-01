namespace Veyra.ViewModels.Device;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the rules of a Health Connect import that do not depend on Android: which days count steps, the units
///               and the size limit.
/// </summary>
public static class HealthImportWindow
{
	#region Constants
	/// <summary>
	/// The most records the server accepts in one import.
	/// </summary>
	public const int MaximumRecords = 500;

	/// <summary>
	/// Grams in a kilogram.
	/// </summary>
	private const decimal GramsPerKilogram = 1000m;

	/// <summary>
	/// The precision of a weight.
	/// </summary>
	private const int WeightDecimals = 2;
	#endregion

	#region Public Methods
	/// <summary>
	/// Converts a weight.
	/// </summary>
	/// <param name="grams">The weight as Health Connect gives it.</param>
	/// <returns>The weight in kilograms.</returns>
	public static decimal Kilograms(double grams) =>
		Math.Round((decimal)grams / GramsPerKilogram, WeightDecimals, MidpointRounding.AwayFromZero);

	/// <summary>
	/// Lists the days whose steps are complete; a day still running would be imported once and never corrected.
	/// </summary>
	/// <param name="fromUtc">The start of the period.</param>
	/// <param name="toUtc">The end of the period.</param>
	/// <param name="zone">The zone that decides where a day starts.</param>
	/// <returns>Each whole day inside the period with its instants, oldest first.</returns>
	public static IReadOnlyList<(DateOnly Date, DateTimeOffset StartUtc, DateTimeOffset EndUtc)> CompleteDays(
		DateTimeOffset fromUtc,
		DateTimeOffset toUtc,
		TimeZoneInfo zone)
	{
		ArgumentNullException.ThrowIfNull(zone);
		var days = new List<(DateOnly, DateTimeOffset, DateTimeOffset)>();
		var date = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(fromUtc, zone).DateTime);
		var start = StartOf(date, zone);
		while (start < toUtc)
		{
			var next = date.AddDays(1);
			var end = StartOf(next, zone);
			if (start >= fromUtc && end <= toUtc)
			{
				days.Add((date, start, end));
			}

			date = next;
			start = end;
		}

		return days;
	}

	/// <summary>
	/// Builds the batch, keeping the newest records when there are more than the server accepts; steps and weights go first.
	/// </summary>
	/// <param name="weights">The weights.</param>
	/// <param name="sleep">The nights.</param>
	/// <param name="activities">The activities.</param>
	/// <param name="steps">The step counts.</param>
	/// <returns>The batch with its record count.</returns>
	public static HealthBatch Batch(
		IReadOnlyList<ImportedWeight> weights,
		IReadOnlyList<ImportedSleep> sleep,
		IReadOnlyList<ImportedActivity> activities,
		IReadOnlyList<ImportedSteps> steps)
	{
		var keptSteps = steps.OrderByDescending(item => item.Date).Take(MaximumRecords).ToList();
		var keptWeights = weights.OrderByDescending(item => item.Date).Take(MaximumRecords - keptSteps.Count).ToList();
		var room = MaximumRecords - keptSteps.Count - keptWeights.Count;
		var keptSleep = sleep.OrderByDescending(item => item.BedAtUtc).Take(room).ToList();
		var keptActivities = activities.OrderByDescending(item => item.StartedAtUtc).Take(room - keptSleep.Count).ToList();
		var count = keptSteps.Count + keptWeights.Count + keptSleep.Count + keptActivities.Count;
		return new HealthBatch(keptWeights, keptSleep, keptActivities, keptSteps, count);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Finds the instant a local day starts; a midnight skipped by a clock change starts an hour later.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <param name="zone">The zone.</param>
	/// <returns>The instant.</returns>
	private static DateTimeOffset StartOf(DateOnly date, TimeZoneInfo zone)
	{
		var local = date.ToDateTime(TimeOnly.MinValue);
		if (zone.IsInvalidTime(local))
		{
			local = local.AddHours(1);
		}

		return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(local, zone), TimeSpan.Zero);
	}
	#endregion
}
