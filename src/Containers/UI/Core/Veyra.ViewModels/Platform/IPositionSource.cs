namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Is the part of reading a position that needs the phone, so that the rules around it run without one.
/// </summary>
public interface IPositionSource
{
	#region Properties
	/// <summary>
	/// Gets a value indicating whether the phone can look for a position now.
	/// </summary>
	bool IsSwitchedOn { get; }
	#endregion

	#region Methods
	/// <summary>
	/// Asks for coarse location access when it is not allowed yet.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether access is allowed.</returns>
	Task<bool> RequestPermissionAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Reads one position, without keeping or watching it.
	/// </summary>
	/// <param name="cancellationToken">A token to stop waiting for the fix.</param>
	/// <returns>The position, or <see langword="null"/> when location is off, not supported or gives no fix.</returns>
	/// <exception cref="InvalidOperationException">The platform refused to read it.</exception>
	Task<CoarsePosition?> ReadAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Finds the last position this app, another app or the system asked for, without looking for a new one.
	/// </summary>
	/// <param name="maximumAge">How old it may be.</param>
	/// <returns>The position, or <see langword="null"/> when there is none that young.</returns>
	/// <exception cref="InvalidOperationException">The platform refused to read it.</exception>
	CoarsePosition? FindRecent(TimeSpan maximumAge);

	/// <summary>
	/// Opens the page of the phone where the person can solve a problem.
	/// </summary>
	/// <param name="problem">Why there was no position.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the page was asked to open.</returns>
	Task OpenSettingsAsync(LocationProblem problem, CancellationToken cancellationToken);
	#endregion
}
