namespace Veyra.Web.Features.Layout;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Veyra.Web.Features.Authentication;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Sends a person whose session ended to the sign-in, or to the signed-out page after their own sign-out,
///               with a full page load so that the cookie is checked.
/// </summary>
public partial class RedirectToSignIn
{
	#region Injected Services
	/// <summary>
	/// Gets or sets the navigation of the page.
	/// </summary>
	[Inject]
	private NavigationManager Navigation { get; set; } = default!; // Set by the framework before any lifecycle method.

	/// <summary>
	/// Gets or sets the identity of the circuit.
	/// </summary>
	[Inject]
	private AuthenticationStateProvider Authentication { get; set; } = default!; // Set by the framework before any lifecycle method.
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override void OnInitialized() => Navigation.NavigateTo(
		Authentication is StaffSessionRevalidator { IsSignedOut: true } ? SignInEndpoints.SignedOutPath : SignInEndpoints.SignInPath,
		forceLoad: true);
	#endregion
}
