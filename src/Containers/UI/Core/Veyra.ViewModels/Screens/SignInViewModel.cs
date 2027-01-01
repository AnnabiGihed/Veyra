namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Drives the welcome and sign-in screens: sign in with Google or look at the demo.
/// </summary>
/// <param name="services">The shared services.</param>
public sealed class SignInViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Properties
	/// <summary>
	/// Gets a value indicating whether the person has to sign in again.
	/// </summary>
	public bool IsSessionEnded => Services.Sessions.State == SessionState.Ended;
	#endregion

	#region Public Methods
	/// <summary>
	/// Signs in with Google.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether an account is signed in.</returns>
	public async Task<bool> SignInAsync(CancellationToken cancellationToken)
	{
		Services.Sessions.StopDemo();
		var failure = await Services.Sessions.SignInAsync(cancellationToken).ConfigureAwait(false);
		if (failure == SignInFailure.None)
		{
			return true;
		}

		Say($"SignIn.{failure}", isProblem: failure != SignInFailure.Cancelled);
		return false;
	}

	/// <summary>
	/// Opens the offline demo.
	/// </summary>
	public void StartDemo() => Services.Sessions.StartDemo();
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override Task LoadCoreAsync(CancellationToken cancellationToken) => Task.CompletedTask;
	#endregion
}
