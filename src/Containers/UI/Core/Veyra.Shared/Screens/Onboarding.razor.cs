namespace Veyra.Shared.Screens;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lets a new person choose features and consents, or skip both.
/// </summary>
public partial class Onboarding
{
	#region Injected Services
	/// <summary>
	/// Gets or sets what moves to the first screen after onboarding.
	/// </summary>
	[Inject]
	private NavigationManager Navigation { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Event Handlers
	/// <summary>
	/// Leaves onboarding for the first screen.
	/// </summary>
	private void Done() => Navigation.NavigateTo(string.Empty);
	#endregion
}
