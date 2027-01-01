namespace Veyra.ViewModels.Reminders;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the persisted map of registered reminders.
/// </summary>
/// <param name="NextRequestCode">The next request code to try.</param>
/// <param name="Reminders">The registered reminders.</param>
public sealed record ReminderRegistry(int NextRequestCode, IReadOnlyList<RegisteredReminder> Reminders)
{
	#region Static Instances
	/// <summary>
	/// Nothing registered; reminder codes start above the alarm range.
	/// </summary>
	public static readonly ReminderRegistry Empty = new(ReminderReconciler.FirstRequestCode, []);
	#endregion
}
