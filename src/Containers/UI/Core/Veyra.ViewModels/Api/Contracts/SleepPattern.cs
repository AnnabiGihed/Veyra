namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Summarizes how long a person sleeps before work days and before free days. The averages follow the Munich
///               Chronotype Questionnaire, see docs/reference/planning-policies.md.
/// </summary>
/// <param name="WorkNightMinutes">The average sleep before a work day, or <see langword="null"/> when no day is worked.</param>
/// <param name="FreeNightMinutes">The average sleep before a free day, or <see langword="null"/> when every day is worked.</param>
/// <param name="WeekAverageMinutes">The average of a week, with each kind of night counted as often as it occurs.</param>
/// <param name="WeeklyLossMinutes">The sleep that the nights before work days lack in a week against that average; zero when they lack none.</param>
public sealed record SleepPattern(
	int? WorkNightMinutes,
	int? FreeNightMinutes,
	int WeekAverageMinutes,
	int WeeklyLossMinutes);
