namespace Veyra.ViewModels.Reminders;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Removes every reminder the phone holds, also when the stored list of the app can no longer be read.
/// </summary>
public interface IReminderReset
{
	#region Methods
	/// <summary>
	/// Cancels every scheduled and shown reminder.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when they are gone.</returns>
	Task CancelAllAsync(CancellationToken cancellationToken);
	#endregion
}
