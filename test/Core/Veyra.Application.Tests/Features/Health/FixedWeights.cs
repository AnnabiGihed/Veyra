namespace Veyra.Application.Tests.Features.Health;

using Veyra.Application.Features.Health;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands in for a weight store with a fixed history.
/// </summary>
/// <param name="entries">The history.</param>
internal sealed class FixedWeights(IReadOnlyList<WeightEntry> entries) : IWeightRepository
{
	#region IWeightRepository Implementation
	/// <inheritdoc />
	public Task<IReadOnlyList<WeightEntry>> ListAsync(AccountId accountId, DateOnly firstDate, DateOnly lastDate, CancellationToken cancellationToken) =>
		Task.FromResult(entries);

	/// <inheritdoc />
	public Task<WeightEntry?> FindLatestAsync(AccountId accountId, CancellationToken cancellationToken) => Task.FromResult<WeightEntry?>(entries[^1]);

	/// <inheritdoc />
	public Task<WeightEntry?> FindLatestExceptAsync(AccountId accountId, WeightEntryId excluded, CancellationToken cancellationToken) =>
		Task.FromResult<WeightEntry?>(null);

	/// <inheritdoc />
	public Task<WeightEntry?> FindAsync(AccountId accountId, WeightEntryId id, CancellationToken cancellationToken) => Task.FromResult<WeightEntry?>(null);

	/// <inheritdoc />
	public Task<WeightEntry?> FindBySourceAsync(AccountId accountId, string sourceId, CancellationToken cancellationToken) => Task.FromResult<WeightEntry?>(null);

	/// <inheritdoc />
	public Task<bool> HasManualAsync(AccountId accountId, DateOnly day, CancellationToken cancellationToken) => Task.FromResult(false);

	/// <inheritdoc />
	public void Add(WeightEntry entry) => throw new NotSupportedException();

	/// <inheritdoc />
	public void Remove(WeightEntry entry) => throw new NotSupportedException();
	#endregion
}
