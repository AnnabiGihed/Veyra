namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands in on a host without location, so that the screens work and say that shops cannot be searched.
/// </summary>
public sealed class NoDeviceLocation : IDeviceLocation
{
	#region IDeviceLocation Implementation
	/// <inheritdoc />
	public Task<LocationReading> GetCoarsePositionAsync(CancellationToken cancellationToken) =>
		Task.FromResult(LocationReading.Without(LocationProblem.SwitchedOff));

	/// <inheritdoc />
	public Task OpenSettingsAsync(LocationProblem problem, CancellationToken cancellationToken) => Task.CompletedTask;
	#endregion
}
