namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Lets an open overlay answer the phone's Back button, which would otherwise leave the screen under it.
/// </summary>
public interface IBackButton
{
	#region Methods
	/// <summary>
	/// Sends Back to the caller until the result is disposed. Call it on the UI thread.
	/// </summary>
	/// <param name="onBack">What Back does meanwhile; it runs on the UI thread.</param>
	/// <returns>What gives Back its usual effect again when it is disposed.</returns>
	IDisposable Intercept(Action onBack);
	#endregion
}
