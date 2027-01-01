namespace Veyra.Shared.Tests.Fakes;

using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Plays the phone's Back button and tells whether someone answers it.
/// </summary>
internal sealed class FakeBackButton : IBackButton, IDisposable
{
	#region Properties
	/// <summary>
	/// Gets what Back does now, or <see langword="null"/> when it has its usual effect.
	/// </summary>
	public Action? Pressed { get; private set; }
	#endregion

	#region IBackButton Implementation
	/// <inheritdoc />
	public IDisposable Intercept(Action onBack)
	{
		Pressed = onBack;
		return this;
	}
	#endregion

	#region IDisposable Implementation
	/// <inheritdoc />
	public void Dispose() => Pressed = null;
	#endregion
}
