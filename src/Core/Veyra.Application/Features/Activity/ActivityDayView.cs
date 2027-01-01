namespace Veyra.Application.Features.Activity;

using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : One day of activity.
/// </summary>
/// <param name="Date">The day.</param>
/// <param name="Planned">The slots of the weekday, none while paused.</param>
/// <param name="Done">The sessions.</param>
/// <param name="Pause">The pause covering the day.</param>
/// <param name="Steps">The typed count, or else the imported one.</param>
/// <param name="Weather">The advice, or null without a forecast.</param>
/// <param name="Reschedule">A free day for a missed slot.</param>
public sealed record ActivityDayView(
	DateOnly Date,
	IReadOnlyList<ActivityPlanView> Planned,
	IReadOnlyList<SessionView> Done,
	PauseView? Pause,
	StepsView? Steps,
	WeatherAdvice? Weather,
	RescheduleSuggestion? Reschedule);
