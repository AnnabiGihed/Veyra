namespace Veyra.ViewModels.Alarms;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Registers wake alarms with Android. Registering a request code again replaces the earlier registration.
/// </summary>
public interface IAlarmScheduler
{
	#region Methods
	/// <summary>
	/// Registers one alarm. An instant in the past rings at once.
	/// </summary>
	/// <param name="registration">The alarm.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>False when Android refused it; it does not throw for a missing permission.</returns>
	Task<bool> RegisterAsync(AlarmRegistration registration, CancellationToken cancellationToken);

	/// <summary>
	/// Removes a registration and anything shown or sounding for it; the request code alone identifies it and an unknown code
	/// is not an error.
	/// </summary>
	/// <param name="requestCode">The number the platform knows the alarm by.</param>
	/// <param name="stableId">The occurrence.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is removed.</returns>
	Task CancelAsync(int requestCode, Guid stableId, CancellationToken cancellationToken);

	/// <summary>
	/// Removes every alarm registration in a range of request codes, for when the record of what is registered was lost.
	/// </summary>
	/// <param name="firstRequestCode">The first code, included.</param>
	/// <param name="lastRequestCode">The last code, included.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when none of them is registered.</returns>
	Task CancelRangeAsync(int firstRequestCode, int lastRequestCode, CancellationToken cancellationToken);

	/// <summary>
	/// Shows the notification that an alarm was missed.
	/// </summary>
	/// <param name="notice">What to show.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>False when it could not be shown; it is then tried again at the next reconciliation.</returns>
	Task<bool> NotifyMissedAsync(MissedAlarmNotice notice, CancellationToken cancellationToken);

	/// <summary>
	/// Rings a test alarm with the real sound and lock-screen experience; it uses no request code of the schedule.
	/// </summary>
	/// <param name="delay">How long from now.</param>
	/// <param name="title">The title to show.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>False when Android refused it.</returns>
	Task<bool> ScheduleTestAsync(TimeSpan delay, string title, CancellationToken cancellationToken);
	#endregion
}
