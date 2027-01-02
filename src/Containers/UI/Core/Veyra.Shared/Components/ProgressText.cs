namespace Veyra.Shared.Components;

using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Progress;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Writes the figures and periods of the gym progress.
/// </summary>
internal static class ProgressText
{
	#region Public Methods
	/// <summary>
	/// Writes a figure with its unit.
	/// </summary>
	/// <param name="words">The texts of the chosen language.</param>
	/// <param name="figure">What was counted.</param>
	/// <param name="value">The total.</param>
	/// <returns>The text, such as "95 min".</returns>
	public static string Of(ILocalizer words, ProgressFigure figure, decimal value)
	{
		var number = value.ToString("N0", words.Culture);
		return figure switch
		{
			ProgressFigure.Minutes => words.Format("Common.Minutes", number),
			ProgressFigure.Weight => words.Format("Gym.Kg", number),
			_ => number,
		};
	}

	/// <summary>
	/// Names a period.
	/// </summary>
	/// <param name="words">The texts of the chosen language.</param>
	/// <param name="span">The length of the period.</param>
	/// <param name="period">The period.</param>
	/// <returns>The month with its year, or the first and last day of the week.</returns>
	public static string NameOf(ILocalizer words, ProgressSpan span, ProgressPeriod period) => span == ProgressSpan.Month
		? period.First.ToString("MMMM yyyy", words.Culture)
		: $"{period.First.ToString("d MMM", words.Culture)} – {period.Last.ToString("d MMM", words.Culture)}";

	/// <summary>
	/// Writes the sets of an exercise on one line.
	/// </summary>
	/// <param name="words">The texts of the chosen language.</param>
	/// <param name="sets">The sets.</param>
	/// <returns>The sets, in order.</returns>
	public static string SetsOf(ILocalizer words, IEnumerable<ExerciseSet> sets) => string.Join(" · ", sets.Select(set => SetText.Of(words, set)));
	#endregion
}
