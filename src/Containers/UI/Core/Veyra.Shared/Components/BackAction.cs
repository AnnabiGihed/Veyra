namespace Veyra.Shared.Components;

using Microsoft.AspNetCore.Components;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Says what the phone's Back button does while this is on the screen. Of several, the one that appeared last
///               answers, so an open question comes before its screen and a screen before the app.
/// </summary>
public sealed class BackAction : ComponentBase, IDisposable
{
	#region Injected Services
	/// <summary>
	/// Gets or sets the phone's Back button.
	/// </summary>
	[Inject]
	private IBackButton BackButton { get; set; } = default!; // Set by the renderer before use.
	#endregion

	#region Parameters
	/// <summary>
	/// Gets or sets a value indicating whether Back does this now.
	/// </summary>
	[Parameter]
	public bool When { get; set; } = true;

	/// <summary>
	/// Gets or sets what Back does.
	/// </summary>
	[Parameter]
	[EditorRequired]
	public EventCallback Do { get; set; }
	#endregion

	#region Fields
	/// <summary>
	/// Holds Back while it does this.
	/// </summary>
	private IDisposable? intercepted;
	#endregion

	#region Lifecycle Methods
	/// <inheritdoc />
	protected override void OnParametersSet()
	{
		if (When)
		{
			intercepted ??= BackButton.Intercept(OnBack);
			return;
		}

		Release();
	}
	#endregion

	#region Event Handlers
	/// <summary>
	/// Runs the action. The phone calls this, not the page, so it moves to the renderer, and the owner of the action is
	/// redrawn by its callback.
	/// </summary>
	private void OnBack() => _ = InvokeAsync(() => Do.InvokeAsync());
	#endregion

	#region Private Helpers
	/// <summary>
	/// Gives Back to who had it before.
	/// </summary>
	private void Release()
	{
		intercepted?.Dispose();
		intercepted = null;
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => Release();
	#endregion
}
