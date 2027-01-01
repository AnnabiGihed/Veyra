namespace Veyra.Shared.Tests.Fakes;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands in for the session with a state the test chooses.
/// </summary>
public sealed class FakeSessions : ISessionManager
{
	#region Events
	/// <inheritdoc />
	public event EventHandler? Changed;
	#endregion

	#region Properties
	/// <inheritdoc />
	public SessionState State { get; set; } = SessionState.SignedIn;

	/// <inheritdoc />
	public Guid? AccountId { get; } = Guid.NewGuid();

	/// <summary>
	/// Gets a value indicating whether the person signed out.
	/// </summary>
	public bool HasSignedOut { get; private set; }

	/// <summary>
	/// Gets or sets a value indicating whether data of an account that left is still on the phone.
	/// </summary>
	public bool IsCleanupPending { get; set; }

	/// <summary>
	/// Gets or sets how many of the next restores fail as the protected storage of a phone can.
	/// </summary>
	public int FailingRestores { get; set; }

	/// <summary>
	/// Gets or sets what a failing restore throws; a busy storage unless a test needs a refused one.
	/// </summary>
	public Exception RestoreFailure { get; set; } = new IOException("The fake storage is busy.");
	#endregion

	#region ISessionManager Implementation
	/// <inheritdoc />
	public Task RestoreAsync(CancellationToken cancellationToken) =>
		FailingRestores-- > 0 ? Task.FromException(RestoreFailure) : Task.CompletedTask;

	/// <inheritdoc />
	public Task<SignInFailure> SignInAsync(CancellationToken cancellationToken) => Task.FromResult(SignInFailure.NotConfigured);

	/// <inheritdoc />
	public Task<AccessToken> GetAccessTokenAsync(string? rejected, CancellationToken cancellationToken) =>
		Task.FromResult(new AccessToken("token", null));

	/// <inheritdoc />
	public Task EndAsync(CancellationToken cancellationToken) => Task.CompletedTask;

	/// <inheritdoc />
	public Task SignOutAsync(CancellationToken cancellationToken)
	{
		HasSignedOut = true;
		return Task.CompletedTask;
	}

	/// <inheritdoc />
	public Task<ApiError?> DeleteAccountAsync(CancellationToken cancellationToken) => Task.FromResult<ApiError?>(null);

	/// <inheritdoc />
	public void StartDemo() => Move(SessionState.Demo);

	/// <inheritdoc />
	public void StopDemo()
	{
		if (State == SessionState.Demo)
		{
			Move(SessionState.SignedOut);
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Changes the state as the real manager would and raises the event.
	/// </summary>
	/// <param name="state">The new state.</param>
	private void Move(SessionState state)
	{
		State = state;
		Changed?.Invoke(this, EventArgs.Empty);
	}
	#endregion
}
