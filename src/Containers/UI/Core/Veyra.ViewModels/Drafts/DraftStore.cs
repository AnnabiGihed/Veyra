namespace Veyra.ViewModels.Drafts;

using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Keeps the drafts in one encrypted file that belongs to one account.
/// </summary>
/// <param name="file">The protected file.</param>
/// <param name="sessions">Tells whose drafts they are.</param>
public sealed class DraftStore(IProtectedFile file, ISessionManager sessions) : IDraftStore, ISessionBoundData, IDisposable
{
	#region Fields
	/// <summary>
	/// Lets one change finish before the next one reads the file.
	/// </summary>
	private readonly SemaphoreSlim gate = new(1, 1);

	/// <summary>
	/// The encrypted file.
	/// </summary>
	private readonly JsonFile<DraftState> store = new(file);
	#endregion

	#region IDraftStore Implementation
	/// <inheritdoc />
	public async Task<DraftState> ReadAsync(CancellationToken cancellationToken)
	{
		await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			return await LoadAsync(cancellationToken).ConfigureAwait(false);
		}
		finally
		{
			gate.Release();
		}
	}

	/// <inheritdoc />
	public async Task<DraftState?> UpdateAsync(Func<DraftState, DraftState> change, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(change);
		await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			if (sessions.State != SessionState.SignedIn || sessions.AccountId is not { } account)
			{
				return null;
			}

			var before = await LoadAsync(cancellationToken).ConfigureAwait(false);
			var after = change(before) with { AccountId = account };
			if (after != before)
			{
				await store.WriteAsync(after, cancellationToken).ConfigureAwait(false);
			}

			return after;
		}
		catch (IOException)
		{
			return null;
		}
		finally
		{
			gate.Release();
		}
	}
	#endregion

	#region ISessionBoundData Implementation
	/// <inheritdoc />
	public async Task ClearAsync(CancellationToken cancellationToken)
	{
		await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			await store.DeleteAsync(cancellationToken).ConfigureAwait(false);
		}
		finally
		{
			gate.Release();
		}
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => gate.Dispose();
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the file and leaves out the drafts of another account.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The stored drafts.</returns>
	private async Task<DraftState> LoadAsync(CancellationToken cancellationToken)
	{
		var stored = await store.ReadAsync(cancellationToken).ConfigureAwait(false) ?? DraftState.Empty;

		// Without an account the phone is restarting and its session is not readable yet; the night must still keep it silent.
		return sessions.AccountId is { } account && stored.AccountId != account ? DraftState.Empty : stored;
	}
	#endregion
}
