namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows sleep planning on Today.
/// </summary>
/// <param name="NextAlarm">The next wake alarm, or <see langword="null"/>.</param>
/// <param name="EmptyReason">Why there is nothing, or null.</param>
public sealed record TodaySleep(
	AlarmView? NextAlarm,
	string? EmptyReason);
