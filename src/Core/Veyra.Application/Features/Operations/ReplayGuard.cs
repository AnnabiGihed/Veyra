namespace Veyra.Application.Features.Operations;

using Pivot.Framework.Domain.Repositories;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Operations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Implements ADR-0017: the receipt and the effect share one save, and the unique receipt key decides a race
///               between two replays.
/// </summary>
/// <param name="receipts">The receipts.</param>
/// <param name="unitOfWork">Saves the effect and the receipt together.</param>
/// <param name="clock">The clock.</param>
public sealed class ReplayGuard(IOperationReceiptRepository receipts, IUnitOfWork unitOfWork, TimeProvider clock) : IReplayGuard
{
	#region IReplayGuard Implementation
	/// <inheritdoc />
	public async Task<Result<Guid>> ApplyOnceAsync(
		AccountId accountId,
		ReplayableOperation operation,
		Func<CancellationToken, Task<Result<Guid>>> applyAsync,
		CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(operation);
		ArgumentNullException.ThrowIfNull(applyAsync);
		if (operation.OperationId == Guid.Empty)
		{
			return Result.Failure<Guid>(OperationErrors.IdentifierMissing);
		}

		var known = await receipts.FindSavedAsync(accountId, operation.OperationId, cancellationToken).ConfigureAwait(false);
		if (known is not null)
		{
			return Answer(known, operation);
		}

		var now = clock.GetUtcNow();
		if (operation.IsExpiredAt(now))
		{
			return Result.Failure<Guid>(OperationErrors.Expired);
		}

		var applied = await applyAsync(cancellationToken).ConfigureAwait(false);
		if (applied.IsFailure)
		{
			return await AnswerFailureAsync(accountId, operation, applied, cancellationToken).ConfigureAwait(false);
		}

		receipts.Add(new OperationReceipt(accountId, operation.OperationId, operation.CommandKind, operation.Fingerprint, applied.Value, now));
		var saved = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
		if (saved.IsSuccess)
		{
			return applied;
		}

		return await AnswerFailureAsync(accountId, operation, Result.Failure<Guid>(saved.Error, saved.ResultExceptionType), cancellationToken).ConfigureAwait(false);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Drops the refused changes and answers with the stored result when a parallel replay of the same action was faster.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="operation">The action.</param>
	/// <param name="failure">The failure of this attempt.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The stored result, or the failure when no other attempt succeeded.</returns>
	private async Task<Result<Guid>> AnswerFailureAsync(AccountId accountId, ReplayableOperation operation, Result<Guid> failure, CancellationToken cancellationToken)
	{
		receipts.DiscardStagedChanges();
		var winner = await receipts.FindSavedAsync(accountId, operation.OperationId, cancellationToken).ConfigureAwait(false);
		return winner is null ? failure : Answer(winner, operation);
	}

	/// <summary>
	/// Answers a replay from its receipt.
	/// </summary>
	/// <param name="receipt">The receipt.</param>
	/// <param name="operation">The replayed action.</param>
	/// <returns>The first result, or a conflict when the identifier belongs to another action.</returns>
	private static Result<Guid> Answer(OperationReceipt receipt, ReplayableOperation operation) =>
		receipt.Proves(operation.CommandKind, operation.Fingerprint)
			? receipt.ResultId
			: Result.Failure<Guid>(OperationErrors.IdentifierReused, ResultExceptionType.Conflict);
	#endregion
}
