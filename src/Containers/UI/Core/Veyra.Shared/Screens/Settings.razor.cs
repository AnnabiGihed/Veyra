namespace Veyra.Shared.Screens;

using Microsoft.AspNetCore.Components;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Changes language, zone, notifications and privacy choices, exports data, signs out and deletes the account.
/// </summary>
public partial class Settings
{
	#region Injected Services
	/// <summary>
	/// Gets or sets what moves to the alarm screen.
	/// </summary>
	[Inject]
	private NavigationManager Navigation { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Event Handlers
	/// <summary>
	/// Shows the screen where alarms are checked and tested.
	/// </summary>
	private void OpenAlarms() => Navigation.NavigateTo("alarms");
	#endregion
}
