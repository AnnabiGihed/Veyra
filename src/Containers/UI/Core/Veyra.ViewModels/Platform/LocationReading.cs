namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Is the answer to asking the phone where it is: a position, or the reason why there is none.
/// </summary>
public sealed record LocationReading
{
	#region Properties
	/// <summary>
	/// Gets the position, or <see langword="null"/> when there is a <see cref="Problem"/>.
	/// </summary>
	public CoarsePosition? Position { get; private init; }

	/// <summary>
	/// Gets the reason why there is no position, or <see langword="null"/> when there is one.
	/// </summary>
	public LocationProblem? Problem { get; private init; }
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates the answer of a phone that knows where it is.
	/// </summary>
	/// <param name="position">The position.</param>
	/// <returns>An answer without a problem.</returns>
	public static LocationReading At(CoarsePosition position) => new() { Position = position };

	/// <summary>
	/// Creates the answer of a phone that gives no position.
	/// </summary>
	/// <param name="problem">The reason.</param>
	/// <returns>An answer without a position.</returns>
	public static LocationReading Without(LocationProblem problem) => new() { Problem = problem };
	#endregion
}
