namespace Veyra.Mobile.SignIn;

using Microsoft.Extensions.Logging;
using Pivot.Framework.Authentication.Google.Android;
using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows Android's Google account chooser through Pivot's Credential Manager adapter.
/// </summary>
/// <param name="loggers">Creates the log that receives only the class of a platform error.</param>
public sealed class CredentialManagerSignIn(ILoggerFactory loggers) : IGoogleSignInProvider
{
	#region Constants
	/// <summary>
	/// Pivot's code for a chooser the person closed.
	/// </summary>
	private const string CancelledCode = "Google.SignInCancelled";
	#endregion

	#region Fields
	/// <summary>
	/// The log of Pivot's adapter.
	/// </summary>
	private readonly ILogger<AndroidGoogleSignIn> logger = loggers.CreateLogger<AndroidGoogleSignIn>();
	#endregion

	#region Properties
	/// <inheritdoc />
	public bool IsConfigured => !string.IsNullOrWhiteSpace(VeyraBuild.GoogleWebClientId);
	#endregion

	#region Public Methods
	/// <inheritdoc />
	public async Task<GoogleIdentity> SignInAsync(string nonce, CancellationToken cancellationToken)
	{
		if (!IsConfigured)
		{
			return new GoogleIdentity(null, SignInFailure.NotConfigured);
		}

		var activity = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
		if (activity is null)
		{
			return new GoogleIdentity(null, SignInFailure.Failed);
		}

		try
		{
			var google = new AndroidGoogleSignIn(VeyraBuild.GoogleWebClientId, logger);
			var result = await google.SignInAsync(activity, nonce, cancellationToken).ConfigureAwait(false);
			if (result.IsSuccess)
			{
				return new GoogleIdentity(result.Value, SignInFailure.None);
			}

			// A caller that stopped waiting gets the cancellation, not an answer about the person.
			cancellationToken.ThrowIfCancellationRequested();
			var isCancelled = string.Equals(result.Error.Code, CancelledCode, StringComparison.Ordinal);
			return new GoogleIdentity(null, isCancelled ? SignInFailure.Cancelled : SignInFailure.Failed);
		}
		catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
		{
			// Android cancelled it on its own.
			return new GoogleIdentity(null, SignInFailure.Cancelled);
		}
	}

	/// <inheritdoc />
	public async Task SignOutAsync(CancellationToken cancellationToken)
	{
		var activity = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
		if (!IsConfigured || activity is null)
		{
			return;
		}

		try
		{
			// A refusal only means that the chooser may preselect the same account; signing out goes on.
			var google = new AndroidGoogleSignIn(VeyraBuild.GoogleWebClientId, logger);
			await google.ClearCredentialStateAsync(activity, cancellationToken).ConfigureAwait(false);
		}
		catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
		{
			// Android cancelled it on its own; the app's own session is already gone.
		}
	}
	#endregion
}
