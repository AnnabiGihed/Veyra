namespace Veyra.Shared.Screens;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Asks for the values the app needs at the first start, and later for what is still missing.
/// </summary>
public partial class Setup
{
	#region Injected Services
	/// <summary>
	/// Gets or sets the navigation.
	/// </summary>
	[Inject]
	private NavigationManager Navigation { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Lifecycle Methods
	/// <summary>
	/// Loads the steps and goes on to Today when nothing is missing, such as for a person who signs in again.
	/// </summary>
	/// <returns>A task that completes when the first step is known.</returns>
	protected override async Task OnInitializedAsync()
	{
		await base.OnInitializedAsync();
		if (Model.IsNothingAsked)
		{
			Navigation.NavigateTo(string.Empty, replace: true);
		}
	}
	#endregion

	#region Event Handlers
	/// <summary>
	/// Shows the next step.
	/// </summary>
	/// <returns>A task that completes when the next step is known.</returns>
	private Task CompleteAsync() => Model.CompleteAsync(Cancel);
	#endregion
}
