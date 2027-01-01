namespace Veyra.ViewModels.Platform;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads weight, sleep, activity and steps from Health Connect after the person opted in.
/// </summary>
public interface IHealthConnectReader
{
	#region Methods
	/// <summary>
	/// Checks availability without prompting.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether Health Connect can be read, needs permission or is absent.</returns>
	Task<HealthConnectAvailability> GetAvailabilityAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Asks for read access.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Whether access was granted.</returns>
	Task<bool> RequestAccessAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Reads records; every record carries the stable source identifier that lets the server skip known ones.
	/// </summary>
	/// <param name="fromUtc">The start of the period.</param>
	/// <param name="toUtc">The end of the period.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The records, with empty lists when there are none.</returns>
	Task<HealthBatch> ReadAsync(DateTimeOffset fromUtc, DateTimeOffset toUtc, CancellationToken cancellationToken);
	#endregion
}
