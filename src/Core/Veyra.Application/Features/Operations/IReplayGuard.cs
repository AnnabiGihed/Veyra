namespace Veyra.Application.Features.Operations;

using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Applies an action of a phone exactly once and saves the effect together with its receipt.
/// </summary>
public interface IReplayGuard
{
	#region Methods
	/// <summary>
	/// Applies an action, or returns the first result when it was applied before.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="operation">The action.</param>
	/// <param name="applyAsync">Stages the effect and returns the identifier of the record it touched. It must not save.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The identifier of the touched record, or a failure: a conflict for a reused identifier, a validation failure for an expired or unidentified action, or the failure of the effect or the save.</returns>
	Task<Result<Guid>> ApplyOnceAsync(
		AccountId accountId,
		ReplayableOperation operation,
		Func<CancellationToken, Task<Result<Guid>>> applyAsync,
		CancellationToken cancellationToken);
	#endregion
}
