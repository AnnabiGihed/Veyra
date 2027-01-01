namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Lets the app answer the phone's Back button, so that it does the same on every screen.
/// </summary>
public interface IBackButton
{
	#region Methods
	/// <summary>
	/// Sends Back to the caller until the result is disposed; of several callers the last one gets it. Call it on the UI thread.
	/// </summary>
	/// <param name="onBack">What Back does meanwhile; it runs on the UI thread.</param>
	/// <returns>What gives Back its usual effect again when it is disposed.</returns>
	IDisposable Intercept(Action onBack);

	/// <summary>
	/// Goes to what the person used before Veyra, without closing it. Call it on the UI thread.
	/// </summary>
	void LeaveApp();
	#endregion
}
