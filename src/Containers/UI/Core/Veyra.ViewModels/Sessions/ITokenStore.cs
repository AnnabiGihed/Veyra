namespace Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the session tokens encrypted on the phone.
/// </summary>
public interface ITokenStore
{
	#region Methods
	/// <summary>
	/// Reads the stored session.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The session, or null when there is none or it cannot be decrypted.</returns>
	Task<StoredSession?> ReadAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Replaces the stored session.
	/// </summary>
	/// <param name="session">The tokens and account to keep.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is stored.</returns>
	Task WriteAsync(StoredSession session, CancellationToken cancellationToken);

	/// <summary>
	/// Forgets the session.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is gone.</returns>
	Task DeleteAsync(CancellationToken cancellationToken);
	#endregion
}
