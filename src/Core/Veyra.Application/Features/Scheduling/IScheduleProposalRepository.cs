namespace Veyra.Application.Features.Scheduling;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores proposals; every read is limited to one account.
/// </summary>
public interface IScheduleProposalRepository
{
	#region Methods
	/// <summary>
	/// Finds one proposal.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="id">The proposal.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked proposal, or <see langword="null"/>.</returns>
	Task<ScheduleProposal?> FindAsync(AccountId accountId, ScheduleProposalId id, CancellationToken cancellationToken);

	/// <summary>
	/// Finds the proposals that were never confirmed.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked unconfirmed proposals.</returns>
	Task<IReadOnlyList<ScheduleProposal>> ListUnconfirmedAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a new proposal.
	/// </summary>
	/// <param name="proposal">The proposal.</param>
	void Add(ScheduleProposal proposal);

	/// <summary>
	/// Stages the removal of a proposal.
	/// </summary>
	/// <param name="proposal">The proposal.</param>
	void Remove(ScheduleProposal proposal);
	#endregion
}
