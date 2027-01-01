namespace Veyra.Jobs.Features.Retail;

using Hangfire;
using Pivot.Framework.Application.Abstractions.Messaging;
using Veyra.Application.Features.Retail.Imports;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Runs the imports that the back office asked for.
/// </summary>
/// <param name="sender">Sends the command.</param>
public sealed class PendingImportJob(ISender sender)
{
	#region Constants
	/// <summary>
	/// How long a second worker waits for the first before giving up.
	/// </summary>
	private const int LockSeconds = 60;
	#endregion

	#region Public Methods
	/// <summary>
	/// Runs every waiting import; one whose source is busy waits for the next time.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when each waiting run was started or left to wait.</returns>
	/// <exception cref="InvalidOperationException">The waiting imports could not be saved.</exception>
	[AutomaticRetry(Attempts = 0)]
	[DisableConcurrentExecution(LockSeconds)]
	public async Task RunAsync(CancellationToken cancellationToken)
	{
		var result = await sender.Send(new ImportPendingPricesCommand(), cancellationToken).ConfigureAwait(false);
		if (result.IsFailure)
		{
			throw new InvalidOperationException($"The waiting price imports failed: {result.Error.Code}");
		}
	}
	#endregion
}
