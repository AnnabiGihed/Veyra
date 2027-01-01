namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Stands in on a host without a Back button of its own, such as a browser.
/// </summary>
public sealed class NoBackButton : IBackButton, IDisposable
{
	#region IBackButton Implementation
	/// <inheritdoc />
	public IDisposable Intercept(Action onBack) => this;

	/// <inheritdoc />
	public void LeaveApp()
	{
		// Nothing was intercepted, so nobody asks for it.
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose()
	{
		// Nothing was intercepted, so nothing is given back.
	}
	#endregion
}
