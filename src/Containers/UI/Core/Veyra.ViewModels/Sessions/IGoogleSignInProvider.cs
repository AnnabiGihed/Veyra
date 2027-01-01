namespace Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the phone's Google account picker; the Android implementation uses Pivot's AndroidGoogleSignIn.
/// </summary>
public interface IGoogleSignInProvider
{
	#region Properties
	/// <summary>
	/// Gets a value indicating whether the build carries a Google web client identifier.
	/// </summary>
	bool IsConfigured { get; }
	#endregion

	#region Methods
	/// <summary>
	/// Asks the person to pick an account.
	/// </summary>
	/// <param name="nonce">The single-use value from the API that the identity token must carry.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The identity token, or the reason there is none; it does not throw for a refusal or a cancellation.</returns>
	Task<GoogleIdentity> SignInAsync(string nonce, CancellationToken cancellationToken);

	/// <summary>
	/// Forgets the chosen account so the next sign-in asks again.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the choice is forgotten; it does not throw.</returns>
	Task SignOutAsync(CancellationToken cancellationToken);
	#endregion
}
