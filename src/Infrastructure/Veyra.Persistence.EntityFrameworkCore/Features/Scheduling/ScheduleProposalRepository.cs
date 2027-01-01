namespace Veyra.Persistence.EntityFrameworkCore.Features.Scheduling;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Scheduling;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Scheduling;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores proposals in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class ScheduleProposalRepository(VeyraDbContext dbContext) : IScheduleProposalRepository
{
	#region IScheduleProposalRepository Implementation
	/// <inheritdoc />
	public Task<ScheduleProposal?> FindAsync(AccountId accountId, ScheduleProposalId id, CancellationToken cancellationToken) =>
		dbContext.Set<ScheduleProposal>().FirstOrDefaultAsync(proposal => proposal.AccountId == accountId && proposal.Id == id, cancellationToken);

	/// <inheritdoc />
	public async Task<IReadOnlyList<ScheduleProposal>> ListUnconfirmedAsync(AccountId accountId, CancellationToken cancellationToken) =>
		await dbContext.Set<ScheduleProposal>()
			.Where(proposal => proposal.AccountId == accountId && proposal.Status != ProposalStatus.Confirmed)
			.ToListAsync(cancellationToken)
			.ConfigureAwait(false);

	/// <inheritdoc />
	public void Add(ScheduleProposal proposal) => dbContext.Add(proposal);

	/// <inheritdoc />
	public void Remove(ScheduleProposal proposal) => dbContext.Remove(proposal);
	#endregion
}
