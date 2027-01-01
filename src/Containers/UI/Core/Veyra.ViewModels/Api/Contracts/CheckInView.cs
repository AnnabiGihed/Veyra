namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The check-in preference and history.
/// </summary>
/// <param name="IsEnabled">Whether reminders are on.</param>
/// <param name="IntervalMonths">The months between them.</param>
/// <param name="Topics">The subjects the person agreed to be asked about.</param>
/// <param name="LastAnsweredOn">The most recent answer, or <see langword="null"/> before the first one.</param>
/// <param name="IsDue">Whether a check-in is due.</param>
/// <param name="Answers">The answers, newest first.</param>
public sealed record CheckInView(
	bool IsEnabled,
	int IntervalMonths,
	IReadOnlyList<CheckInTopic> Topics,
	DateOnly? LastAnsweredOn,
	bool IsDue,
	IReadOnlyList<CheckInAnswerView> Answers);
