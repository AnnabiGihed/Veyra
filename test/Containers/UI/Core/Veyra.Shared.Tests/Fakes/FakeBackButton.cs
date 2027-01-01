namespace Veyra.Shared.Tests.Fakes;

using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Plays the phone's Back button: the last one to ask for Back gets it, as on Android.
/// </summary>
internal sealed class FakeBackButton : IBackButton
{
	#region Fields
	/// <summary>
	/// Who answers Back, the last one first in line.
	/// </summary>
	private readonly List<Action> answers = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets how many parts of the app want to answer Back.
	/// </summary>
	public int Answers => answers.Count;

	/// <summary>
	/// Gets a value indicating whether the app was left.
	/// </summary>
	public bool HasLeft { get; private set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Presses Back.
	/// </summary>
	public void Press() => answers[^1]();
	#endregion

	#region IBackButton Implementation
	/// <inheritdoc />
	public IDisposable Intercept(Action onBack)
	{
		answers.Add(onBack);
		return new Interception(() => answers.Remove(onBack));
	}

	/// <inheritdoc />
	public void LeaveApp() => HasLeft = true;
	#endregion

	#region Nested Types
	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 01-2027
	/// Purpose     : Gives Back to who had it before.
	/// </summary>
	/// <param name="release">What ends the interception.</param>
	private sealed class Interception(Action release) : IDisposable
	{
		#region IDisposable Implementation
		/// <inheritdoc />
		public void Dispose() => release();
		#endregion
	}
	#endregion
}
