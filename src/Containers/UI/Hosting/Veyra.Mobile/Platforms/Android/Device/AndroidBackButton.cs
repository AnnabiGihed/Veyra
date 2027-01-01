namespace Veyra.Mobile.Device;

using AndroidX.Activity;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Answers Android's Back for an open overlay, before the web view goes back a page or the app closes.
/// </summary>
public sealed class AndroidBackButton : IBackButton
{
	#region IBackButton Implementation
	/// <inheritdoc />
	public IDisposable Intercept(Action onBack)
	{
		var interception = new BackInterception(onBack);

		// Android asks the callback added last, so this one comes before those of the window and the web view.
		(Microsoft.Maui.ApplicationModel.Platform.CurrentActivity as ComponentActivity)?.OnBackPressedDispatcher.AddCallback(interception);
		return interception;
	}
	#endregion
}
