namespace Veyra.Persistence.EntityFrameworkCore.Features.Operations;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Operations;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Notifications;
using Veyra.Domain.Features.Operations;
using Veyra.Domain.Features.Scheduling;
using Veyra.Persistence.EntityFrameworkCore.Features.Accounts;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Deletes records past their retention directly in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class RetentionStore(VeyraDbContext dbContext) : IRetentionStore
{
	#region Constants
	/// <summary>
	/// How many days a proposal is kept after it expired.
	/// </summary>
	private const int ProposalRetentionDays = 30;

	/// <summary>
	/// The days a push attempt is kept; long past any repeat of its event.
	/// </summary>
	private const int PushAttemptRetentionDays = 30;
	#endregion

	#region IRetentionStore Implementation
	/// <inheritdoc />
	public async Task<RetentionCounts> PurgeAsync(DateTimeOffset now, CancellationToken cancellationToken)
	{
		var oldestReceipt = now - OperationReceipt.Retention;
		var receipts = await dbContext.Set<OperationReceipt>()
			.Where(receipt => receipt.AppliedAtUtc < oldestReceipt)
			.ExecuteDeleteAsync(cancellationToken)
			.ConfigureAwait(false);
		var challenges = await dbContext.Set<SignInChallengeRow>()
			.Where(challenge => challenge.ExpiresAtUtc <= now)
			.ExecuteDeleteAsync(cancellationToken)
			.ConfigureAwait(false);

		// A revoked session that could still be alive stays, so that a reused token is recognised.
		var oldestIssue = now - Account.SlidingLifetime;

		// A push token is kept only while its device can still refresh; the attempts to reach it go with it.
		var devices = await dbContext.Set<PushDevice>()
			.Where(device => !dbContext.Set<DeviceSession>().Any(session => session.FamilyId == device.SessionFamilyId
				&& !session.IsRevoked
				&& session.RotatedAtUtc == null
				&& session.ExpiresAtUtc > now
				&& session.IssuedAtUtc > oldestIssue))
			.ExecuteDeleteAsync(cancellationToken)
			.ConfigureAwait(false);
		var sessions = await dbContext.Set<DeviceSession>()
			.Where(session => session.ExpiresAtUtc <= now || session.IssuedAtUtc <= oldestIssue)
			.ExecuteDeleteAsync(cancellationToken)
			.ConfigureAwait(false);
		var oldestProposal = now.AddDays(-ProposalRetentionDays);
		var proposals = await dbContext.Set<ScheduleProposal>()
			.Where(proposal => proposal.ExpiresAtUtc < oldestProposal)
			.ExecuteDeleteAsync(cancellationToken)
			.ConfigureAwait(false);
		var oldestAttempt = now.AddDays(-PushAttemptRetentionDays);
		var attempts = await dbContext.Set<PushAttempt>()
			.Where(attempt => attempt.AtUtc < oldestAttempt)
			.ExecuteDeleteAsync(cancellationToken)
			.ConfigureAwait(false);
		return new RetentionCounts(receipts, challenges, sessions, proposals, attempts, devices);
	}
	#endregion
}
