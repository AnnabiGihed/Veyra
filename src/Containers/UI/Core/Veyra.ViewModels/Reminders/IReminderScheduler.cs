namespace Veyra.ViewModels.Reminders;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Schedules reminder notifications with Android, one channel per category; exactness is not required.
/// </summary>
public interface IReminderScheduler
{
	#region Methods
	/// <summary>
	/// Schedules one notification, replacing any with the same request code.
	/// </summary>
	/// <param name="registration">The reminder.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>False when Android refused it; it does not throw for a missing permission.</returns>
	Task<bool> ScheduleAsync(ReminderRegistration registration, CancellationToken cancellationToken);

	/// <summary>
	/// Removes a scheduled notification; an unknown code is not an error.
	/// </summary>
	/// <param name="requestCode">The number the platform knows the reminder by.</param>
	/// <param name="id">The reminder.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is removed.</returns>
	Task CancelAsync(int requestCode, Guid id, CancellationToken cancellationToken);
	#endregion
}
