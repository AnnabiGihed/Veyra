namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives the opening interval of a store on one weekday.
/// </summary>
/// <param name="Day">The weekday.</param>
/// <param name="Opens">The opening time.</param>
/// <param name="Closes">The closing time.</param>
public sealed record OpeningHours(
	DayOfWeek Day,
	TimeOnly Opens,
	TimeOnly Closes);
