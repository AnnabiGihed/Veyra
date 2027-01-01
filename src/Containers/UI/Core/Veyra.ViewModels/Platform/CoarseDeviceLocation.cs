namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives one position with about a kilometre of precision, or says why the phone cannot or may not tell.
/// </summary>
/// <param name="source">Reads from the phone.</param>
/// <param name="clock">Times the wait for a fix.</param>
public sealed class CoarseDeviceLocation(IPositionSource source, TimeProvider clock) : IDeviceLocation
{
	#region Constants
	/// <summary>
	/// Two decimals of a degree are about a kilometre.
	/// </summary>
	private const int Decimals = 2;
	#endregion

	#region Static Instances
	/// <summary>
	/// How long a fix may take; the permission question is not counted. Indoors a first fix often takes over ten seconds.
	/// </summary>
	public static readonly TimeSpan FixLimit = TimeSpan.FromSeconds(20);
	#endregion

	#region IDeviceLocation Implementation
	/// <inheritdoc />
	public async Task<LocationReading> GetCoarsePositionAsync(CancellationToken cancellationToken)
	{
		if (!await source.RequestPermissionAsync(cancellationToken).ConfigureAwait(false))
		{
			return LocationReading.Without(LocationProblem.NotAllowed);
		}

		if (!source.IsSwitchedOn)
		{
			return LocationReading.Without(LocationProblem.SwitchedOff);
		}

		try
		{
			var found = await FindFixAsync(cancellationToken).ConfigureAwait(false) ?? source.FindRecent();
			return found is null
				? LocationReading.Without(LocationProblem.NotFound)
				: LocationReading.At(new CoarsePosition(Math.Round(found.Latitude, Decimals), Math.Round(found.Longitude, Decimals)));
		}
		catch (InvalidOperationException)
		{
			return LocationReading.Without(LocationProblem.NotFound);
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Waits for a fix, but not longer than the limit.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The fix, or <see langword="null"/> when none came in time.</returns>
	private async Task<CoarsePosition?> FindFixAsync(CancellationToken cancellationToken)
	{
		using var limit = new CancellationTokenSource(FixLimit, clock);
		using var either = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, limit.Token);
		try
		{
			return await source.ReadAsync(either.Token).ConfigureAwait(false);
		}
		catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
		{
			return null;
		}
	}
	#endregion
}
