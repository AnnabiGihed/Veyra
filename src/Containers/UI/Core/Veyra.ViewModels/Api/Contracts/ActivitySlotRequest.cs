namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a weekly slot.
/// </summary>
/// <param name="Weekday">The day of the week it repeats on.</param>
/// <param name="Anchor">What the slot is tied to.</param>
/// <param name="Time">The clock time, only for <see cref="ActivityAnchor.AtTime"/>.</param>
/// <param name="Kind">The sport or movement planned.</param>
/// <param name="Minutes">The duration.</param>
/// <param name="IsOutdoor">Whether it happens outside.</param>
/// <param name="IndoorAlternative">What to do instead indoors when the weather is bad, or <see langword="null"/>.</param>
/// <param name="PreparationMinutes">The preparation time.</param>
/// <param name="TravelMinutes">The travel time.</param>
public sealed record ActivitySlotRequest(
	DayOfWeek Weekday,
	ActivityAnchor Anchor,
	TimeOnly? Time,
	ActivityKind Kind,
	int Minutes,
	bool IsOutdoor,
	ActivityKind? IndoorAlternative,
	int? PreparationMinutes,
	int? TravelMinutes);
