namespace Veyra.ViewModels.Reminders;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the encrypted file from which reminders are restored.
/// </summary>
/// <param name="Reminders">The reminders last fetched.</param>
/// <param name="Registry">What is registered.</param>
public sealed record ReminderState(IReadOnlyList<ScheduledReminder> Reminders, ReminderRegistry Registry)
{
	#region Static Instances
	/// <summary>
	/// A phone that never synchronized.
	/// </summary>
	public static readonly ReminderState Empty = new([], ReminderRegistry.Empty);
	#endregion

	#region Properties
	/// <summary>
	/// Gets the account the file belongs to; another account never reads it.
	/// </summary>
	public Guid? AccountId { get; init; }
	#endregion
}
