namespace Veyra.Persistence.EntityFrameworkCore.Features.Notifications;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Notifications;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Notifications;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores push devices and attempts in PostgreSQL.
/// </summary>
/// <param name="dbContext">The database context.</param>
public sealed class PushDeviceRepository(VeyraDbContext dbContext) : IPushDeviceRepository
{
	#region IPushDeviceRepository Implementation
	/// <inheritdoc />
	public async Task<IReadOnlyList<PushDevice>> ListAsync(AccountId accountId, CancellationToken cancellationToken) =>
		await dbContext.Set<PushDevice>().Where(row => row.AccountId == accountId).ToListAsync(cancellationToken).ConfigureAwait(false);

	/// <inheritdoc />
	public async Task<IReadOnlyList<PushDevice>> ListByTokenAsync(string token, CancellationToken cancellationToken)
	{
		var hash = PushDevice.HashOf(token);
		return await dbContext.Set<PushDevice>().Where(row => row.TokenHash == hash).ToListAsync(cancellationToken).ConfigureAwait(false);
	}

	/// <inheritdoc />
	public Task<bool> HasAttemptAsync(Guid attemptId, CancellationToken cancellationToken) =>
		dbContext.Set<PushAttempt>().AnyAsync(row => row.Id == attemptId, cancellationToken);

	/// <inheritdoc />
	public void Add(PushDevice device) => dbContext.Add(device);

	/// <inheritdoc />
	public void Add(PushAttempt attempt) => dbContext.Add(attempt);

	/// <inheritdoc />
	public void Remove(PushDevice device) => dbContext.Remove(device);
	#endregion
}
