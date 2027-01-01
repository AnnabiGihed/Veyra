namespace Veyra.Application.Features.Operations;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Operations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the proofs of applied actions.
/// </summary>
public interface IOperationReceiptRepository
{
	#region Methods
	/// <summary>
	/// Finds the receipt of an action in the database, never in the staged changes, so that a replay that lost a race sees the
	/// winner.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="operationId">The identifier the phone chose.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The receipt, or <see langword="null"/> when the action was not applied.</returns>
	Task<OperationReceipt?> FindSavedAsync(AccountId accountId, Guid operationId, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a receipt in the current unit of work.
	/// </summary>
	/// <param name="receipt">The receipt.</param>
	void Add(OperationReceipt receipt);

	/// <summary>
	/// Drops every change of the current unit of work, so that a refused action cannot be saved together with a later one.
	/// </summary>
	void DiscardStagedChanges();
	#endregion
}
