namespace Veyra.ViewModels.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the outcome of a reconciliation.
/// </summary>
/// <param name="Operations">The changes to make, cancellations first.</param>
/// <param name="Registry">What is registered once they succeed.</param>
/// <param name="Statuses">The future alarms and how each reaches the person.</param>
/// <param name="Warnings">What to tell the person.</param>
public sealed record AlarmPlan(
	IReadOnlyList<AlarmOperation> Operations,
	AlarmRegistry Registry,
	IReadOnlyList<AlarmStatus> Statuses,
	IReadOnlyList<AlarmWarning> Warnings)
{
	#region Properties
	/// <summary>
	/// Gets the alarms this reconciliation found to be missed.
	/// </summary>
	public IReadOnlyList<MissedAlarm> Missed { get; init; } = [];
	#endregion
}
