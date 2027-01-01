namespace Veyra.Application.Features.Operations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Removes records that no longer serve a purpose.
/// </summary>
public interface IRetentionStore
{
	#region Methods
	/// <summary>
	/// Removes old operation receipts, expired sign-in challenges, dead sessions and long expired schedule proposals.
	/// </summary>
	/// <param name="now">The current time.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The number removed of each.</returns>
	Task<RetentionCounts> PurgeAsync(DateTimeOffset now, CancellationToken cancellationToken);
	#endregion
}
