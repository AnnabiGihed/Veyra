namespace Veyra.ViewModels.Tests.Fakes;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands in for the session with a state the test chooses.
/// </summary>
public sealed class FakeSessions : ISessionManager
{
	#region Properties
	/// <inheritdoc />
	public SessionState State { get; set; } = SessionState.SignedIn;

	/// <inheritdoc />
	public Guid? AccountId { get; set; } = Guid.NewGuid();
	#endregion

	#region Events
	/// <inheritdoc />
	public event EventHandler? Changed;
	#endregion

	#region ISessionManager Implementation
	/// <inheritdoc />
	public Task RestoreAsync(CancellationToken cancellationToken) => Task.CompletedTask;

	/// <inheritdoc />
	public Task<SignInFailure> SignInAsync(CancellationToken cancellationToken) => Task.FromResult(SignInFailure.None);

	/// <inheritdoc />
	public Task<AccessToken> GetAccessTokenAsync(string? rejected, CancellationToken cancellationToken) =>
		Task.FromResult(new AccessToken("token", null));

	/// <inheritdoc />
	public Task EndAsync(CancellationToken cancellationToken)
	{
		State = SessionState.Ended;
		Changed?.Invoke(this, EventArgs.Empty);
		return Task.CompletedTask;
	}

	/// <inheritdoc />
	public Task SignOutAsync(CancellationToken cancellationToken)
	{
		State = SessionState.SignedOut;
		return Task.CompletedTask;
	}

	/// <inheritdoc />
	public Task<ApiError?> DeleteAccountAsync(CancellationToken cancellationToken) => Task.FromResult<ApiError?>(null);

	/// <inheritdoc />
	public void StartDemo() => State = SessionState.Demo;

	/// <inheritdoc />
	public void StopDemo() => State = SessionState.SignedOut;
	#endregion
}
