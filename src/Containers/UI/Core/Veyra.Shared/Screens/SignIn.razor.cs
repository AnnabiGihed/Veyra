namespace Veyra.Shared.Screens;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the privacy notice and signs in with Google.
/// </summary>
public partial class SignIn
{
	#region Injected Services
	/// <summary>
	/// Gets or sets what leaves the sign-in screen once signed in.
	/// </summary>
	[Inject]
	private NavigationManager Navigation { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Fields
	/// <summary>
	/// Tells whether a sign-in runs.
	/// </summary>
	private bool isWorking;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the privacy notice to read before signing in, in the chosen language.
	/// </summary>
	private string Privacy => ConsentTexts.PrivacyNotice(Words.Language);
	#endregion

	#region Event Handlers
	/// <summary>
	/// Signs in with Google and moves on when a session exists.
	/// </summary>
	/// <returns>A task that completes when the sign-in succeeded, failed or was cancelled.</returns>
	private async Task SignInAsync()
	{
		isWorking = true;
		var isSignedIn = await Model.SignInAsync(Cancel);
		isWorking = false;
		if (isSignedIn)
		{
			Navigation.NavigateTo("onboarding");
		}
	}
	#endregion
}
