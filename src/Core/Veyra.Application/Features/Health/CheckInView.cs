namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The check-in preference and history.
/// </summary>
/// <param name="IsEnabled">Whether reminders are on.</param>
/// <param name="IntervalMonths">The months between them.</param>
/// <param name="Topics">The topics.</param>
/// <param name="LastAnsweredOn">The last answer.</param>
/// <param name="IsDue">Whether a check-in is due.</param>
/// <param name="Answers">The answers, newest first.</param>
public sealed record CheckInView(
	bool IsEnabled,
	int IntervalMonths,
	IReadOnlyList<CheckInTopic> Topics,
	DateOnly? LastAnsweredOn,
	bool IsDue,
	IReadOnlyList<CheckInAnswerView> Answers)
{
	#region Factory Methods
	/// <summary>
	/// Builds the view of a check-in.
	/// </summary>
	/// <param name="checkIn">The check-in.</param>
	/// <param name="today">The current date.</param>
	/// <returns>The view.</returns>
	public static CheckInView From(HealthCheckIn checkIn, DateOnly today)
	{
		ArgumentNullException.ThrowIfNull(checkIn);
		var answers = checkIn.Answers.OrderByDescending(answer => answer.AnsweredOn)
			.Select(answer => new CheckInAnswerView(
				answer.Topic,
				answer.Outcome,
				answer.PlannedOn,
				answer.Notes.Split('\n', StringSplitOptions.RemoveEmptyEntries),
				answer.AnsweredOn))
			.ToList();
		return new(checkIn.IsEnabled, checkIn.IntervalMonths, checkIn.Topics.ToList(), checkIn.LastAnsweredOn, checkIn.IsDueOn(today), answers);
	}
	#endregion
}
