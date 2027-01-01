namespace Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Gives one position with about a kilometre of precision, and nothing when the phone cannot or may not tell.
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
	/// How long a fix may take; the permission question is not counted.
	/// </summary>
	public static readonly TimeSpan FixLimit = TimeSpan.FromSeconds(10);
	#endregion

	#region IDeviceLocation Implementation
	/// <inheritdoc />
	public async Task<CoarsePosition?> GetCoarsePositionAsync(CancellationToken cancellationToken)
	{
		if (!await source.RequestPermissionAsync(cancellationToken).ConfigureAwait(false))
		{
			return null;
		}

		using var limit = new CancellationTokenSource(FixLimit, clock);
		using var either = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, limit.Token);
		try
		{
			var fix = await source.ReadAsync(either.Token).ConfigureAwait(false);
			return fix is null ? null : new CoarsePosition(Math.Round(fix.Latitude, Decimals), Math.Round(fix.Longitude, Decimals));
		}
		catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
		{
			return null;
		}
		catch (InvalidOperationException)
		{
			return null;
		}
	}
	#endregion
}
