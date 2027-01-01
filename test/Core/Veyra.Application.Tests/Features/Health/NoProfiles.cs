namespace Veyra.Application.Tests.Features.Health;

using Veyra.Application.Features.Health;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stands in for the profile store where a test hands the records over directly.
/// </summary>
internal sealed class NoProfiles : IHealthProfileRepository
{
	#region IHealthProfileRepository Implementation
	/// <inheritdoc />
	public Task<HealthProfile?> FindProfileAsync(AccountId accountId, CancellationToken cancellationToken) => Task.FromResult<HealthProfile?>(null);

	/// <inheritdoc />
	public Task<WeightGoal?> FindGoalAsync(AccountId accountId, CancellationToken cancellationToken) => Task.FromResult<WeightGoal?>(null);

	/// <inheritdoc />
	public Task<HealthCheckIn?> FindCheckInAsync(AccountId accountId, CancellationToken cancellationToken) => Task.FromResult<HealthCheckIn?>(null);

	/// <inheritdoc />
	public void Add(HealthProfile profile) => throw new NotSupportedException();

	/// <inheritdoc />
	public void Add(WeightGoal goal) => throw new NotSupportedException();

	/// <inheritdoc />
	public void Add(HealthCheckIn checkIn) => throw new NotSupportedException();

	/// <inheritdoc />
	public void Remove(WeightGoal goal) => throw new NotSupportedException();
	#endregion
}
