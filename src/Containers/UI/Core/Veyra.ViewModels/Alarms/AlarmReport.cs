namespace Veyra.ViewModels.Alarms;

using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is what the alarm screen shows after a synchronization.
/// </summary>
/// <param name="Statuses">The future alarms.</param>
/// <param name="Warnings">What to tell the person.</param>
/// <param name="Permissions">What Android allows.</param>
/// <param name="FetchedAtUtc">When the schedule was last fetched, or null.</param>
/// <param name="IsEnabled">Whether the Sleep feature is on.</param>
public sealed record AlarmReport(
	IReadOnlyList<AlarmStatus> Statuses,
	IReadOnlyList<AlarmWarning> Warnings,
	AlarmPermissions Permissions,
	DateTimeOffset? FetchedAtUtc,
	bool IsEnabled)
{
	#region Properties
	/// <summary>
	/// Gets the alarms that did not sound in the last two days.
	/// </summary>
	public IReadOnlyList<MissedAlarm> Missed { get; init; } = [];
	#endregion
}
