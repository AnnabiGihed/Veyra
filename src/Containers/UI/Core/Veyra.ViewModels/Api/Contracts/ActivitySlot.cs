namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : One planned weekly activity.
/// </summary>
/// <param name="Weekday">The day of the week.</param>
/// <param name="Anchor">What the slot is tied to.</param>
/// <param name="Time">The time, for a slot at a time.</param>
/// <param name="Kind">The sport or movement planned.</param>
/// <param name="Minutes">The duration.</param>
/// <param name="IsOutdoor">Whether it happens outside.</param>
/// <param name="IndoorAlternative">What to do instead indoors when the weather is bad, or <see langword="null"/>.</param>
/// <param name="PreparationMinutes">The time to get ready.</param>
/// <param name="TravelMinutes">The time to get there and back.</param>
public sealed record ActivitySlot(
	DayOfWeek Weekday,
	ActivityAnchor Anchor,
	TimeOnly? Time,
	ActivityKind Kind,
	int Minutes,
	bool IsOutdoor,
	ActivityKind? IndoorAlternative,
	int PreparationMinutes,
	int TravelMinutes);
