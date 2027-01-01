namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives the phone's position once, when the person asks for shops nearby. Implementations ask the platform for
///               coarse accuracy only, ask permission at that moment, and neither keep, log nor watch the position.
/// </summary>
public interface IDeviceLocation
{
	#region Methods
	/// <summary>
	/// Reads one coarse position. Call it only in answer to a tap, because it may show a permission question.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The position, or <see langword="null"/> when permission is refused, location is off or no fix is found.</returns>
	Task<CoarsePosition?> GetCoarsePositionAsync(CancellationToken cancellationToken);
	#endregion
}
