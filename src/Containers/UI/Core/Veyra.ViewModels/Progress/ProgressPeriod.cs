namespace Veyra.ViewModels.Progress;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : The visits to the gym in one week or month and what they add up to.
/// </summary>
/// <param name="First">The first day.</param>
/// <param name="Last">The last day, which can lie ahead.</param>
/// <param name="Visits">The visits, newest first.</param>
public sealed record ProgressPeriod(DateOnly First, DateOnly Last, IReadOnlyList<WorkoutVisit> Visits)
{
	#region Public Methods
	/// <summary>
	/// Adds up one figure.
	/// </summary>
	/// <param name="figure">What to count.</param>
	/// <returns>The total; zero in a period without visits.</returns>
	public decimal TotalOf(ProgressFigure figure) => figure switch
	{
		ProgressFigure.Minutes => Visits.Sum(visit => visit.Minutes),
		ProgressFigure.Sets => Visits.Sum(visit => visit.Sets),
		ProgressFigure.Weight => Visits.Sum(visit => visit.WeightKg),
		_ => Visits.Count,
	};
	#endregion
}
