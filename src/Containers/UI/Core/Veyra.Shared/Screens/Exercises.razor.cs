namespace Veyra.Shared.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Lists the gym exercises and machines to look up how they work.
/// </summary>
public partial class Exercises
{
	#region Event Handlers
	/// <summary>
	/// Opens or closes the guide of an exercise.
	/// </summary>
	/// <param name="code">The exercise, or <see langword="null"/> to close it.</param>
	private void Explain(string? code) => Model.Chooser.Explained = code;
	#endregion
}
