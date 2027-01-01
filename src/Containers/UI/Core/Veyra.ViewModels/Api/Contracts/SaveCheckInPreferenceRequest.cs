namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the check-in preference.
/// </summary>
/// <param name="IsEnabled">Whether reminders are on.</param>
/// <param name="IntervalMonths">The months between them.</param>
/// <param name="Topics">The subjects the person agrees to be asked about.</param>
public sealed record SaveCheckInPreferenceRequest(
	bool IsEnabled,
	int IntervalMonths,
	IReadOnlyList<CheckInTopic> Topics);
