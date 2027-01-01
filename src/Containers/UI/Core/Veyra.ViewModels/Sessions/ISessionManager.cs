namespace Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Owns the session of the person using the app.
/// </summary>
public interface ISessionManager
{
	#region Events
	/// <summary>
	/// Raised when <see cref="State"/> changes.
	/// </summary>
	event EventHandler? Changed;
	#endregion

	#region Properties
	/// <summary>
	/// Gets who is using the app.
	/// </summary>
	SessionState State { get; }

	/// <summary>
	/// Gets the account signed in or whose session ended, or null.
	/// </summary>
	Guid? AccountId { get; }

	/// <summary>
	/// Gets a value indicating whether something of an account that left could not be removed; it is tried again at the next start.
	/// </summary>
	bool IsCleanupPending => false;
	#endregion

	#region Methods
	/// <summary>
	/// Loads the stored session at launch.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when <see cref="State"/> is known.</returns>
	Task RestoreAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Signs in with Google; a different account than before first removes the previous account's data.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Why it failed, or <see cref="SignInFailure.None"/>.</returns>
	Task<SignInFailure> SignInAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Gets a usable access token, renewing it under a lock so that only one renewal runs.
	/// </summary>
	/// <param name="rejected">The token the server just refused, or null.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The token or the reason there is none.</returns>
	Task<AccessToken> GetAccessTokenAsync(string? rejected, CancellationToken cancellationToken);

	/// <summary>
	/// Records that the server ended the session, keeping the account's unsent actions.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the tokens are gone.</returns>
	Task EndAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Signs out and removes everything of the account from the phone.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the phone is clean.</returns>
	Task SignOutAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Deletes the account on the server and then removes everything of it from the phone.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The failure when the server did not delete the account; the phone then keeps its data.</returns>
	Task<Api.ApiError?> DeleteAccountAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Starts the offline demo.
	/// </summary>
	void StartDemo();

	/// <summary>
	/// Leaves the demo.
	/// </summary>
	void StopDemo();
	#endregion
}
