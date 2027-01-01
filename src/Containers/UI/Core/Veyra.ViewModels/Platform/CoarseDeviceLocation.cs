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
	/// How long a fix may take; the permission question is not counted. Android itself gives up after thirty seconds.
	/// </summary>
	public static readonly TimeSpan FixLimit = TimeSpan.FromSeconds(30);

	/// <summary>
	/// How old a known position may be to be used at once. Android gives an app with approximate access a new position only
	/// about every ten minutes, so a second search within that time would otherwise wait in vain.
	/// </summary>
	public static readonly TimeSpan FreshAge = TimeSpan.FromMinutes(15);

	/// <summary>
	/// How old a known position may be when no new one comes. The shops found show their town, so a position that is no
	/// longer right is seen for what it is.
	/// </summary>
	public static readonly TimeSpan FallbackAge = TimeSpan.FromHours(24);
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
			var found = source.FindRecent(FreshAge)
				?? await FindFixAsync(cancellationToken).ConfigureAwait(false)
				?? source.FindRecent(FallbackAge);
			return found is null
				? LocationReading.Without(LocationProblem.NotFound)
				: LocationReading.At(new CoarsePosition(Math.Round(found.Latitude, Decimals), Math.Round(found.Longitude, Decimals)));
		}
		catch (InvalidOperationException)
		{
			return LocationReading.Without(LocationProblem.NotFound);
		}
	}

	/// <inheritdoc />
	public Task OpenSettingsAsync(LocationProblem problem, CancellationToken cancellationToken) =>
		source.OpenSettingsAsync(problem, cancellationToken);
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
