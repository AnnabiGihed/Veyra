namespace Veyra.Application.Features.Health.SaveCheckInPreference;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Changes the check-in preference.
/// </summary>
/// <param name="IsEnabled">Whether reminders are on.</param>
/// <param name="IntervalMonths">The months between them.</param>
/// <param name="Topics">The topics.</param>
public sealed record SaveCheckInPreferenceCommand(
	bool IsEnabled,
	int IntervalMonths,
	IReadOnlyList<CheckInTopic> Topics) : ICommand<CheckInView>;
