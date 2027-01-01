namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : One day of activity.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Planned">The slots of the weekday, none while paused.</param>
/// <param name="Done">The sessions.</param>
/// <param name="Pause">The pause in force on this day, or <see langword="null"/>.</param>
/// <param name="Steps">The steps counted that day, or <see langword="null"/> when none were recorded.</param>
/// <param name="Weather">The forecast and indoor alternatives, or <see langword="null"/> when no weather is known.</param>
/// <param name="Reschedule">A suggested new day for a missed activity, or <see langword="null"/>.</param>
public sealed record ActivityDayView(
	DateOnly Date,
	IReadOnlyList<ActivityPlanView> Planned,
	IReadOnlyList<SessionView> Done,
	PauseView? Pause,
	StepsView? Steps,
	WeatherAdvice? Weather,
	RescheduleSuggestion? Reschedule);
