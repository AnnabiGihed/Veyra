namespace Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is something on the phone that belongs to one account: it goes when that account signs out, is deleted or is
///               replaced.
/// </summary>
public interface ISessionBoundData
{
	#region Methods
	/// <summary>
	/// Removes the account's data and cancels what was scheduled for it.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when nothing of the account is left.</returns>
	Task ClearAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Says whose data may be read from now on; only data that cannot ask the session itself needs it.
	/// </summary>
	/// <param name="accountId">The account, or null for nobody.</param>
	void Bind(Guid? accountId)
	{
		// Data that reads the session itself has nothing to remember.
	}
	#endregion
}
