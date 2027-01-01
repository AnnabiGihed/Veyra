namespace Veyra.Persistence.EntityFrameworkCore.Features.Health;

using Microsoft.EntityFrameworkCore;
using Veyra.Application.Features.Health;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Health;
using Veyra.Persistence.EntityFrameworkCore.Features.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Implements <see cref="IHealthProfileRepository"/> on the database.
/// </summary>
/// <param name="dbContext">The database.</param>
public sealed class HealthProfileRepository(VeyraDbContext dbContext) : IHealthProfileRepository
{
	#region IHealthProfileRepository Implementation
	/// <inheritdoc />
	public Task<HealthProfile?> FindProfileAsync(AccountId accountId, CancellationToken cancellationToken) =>
		dbContext.Set<HealthProfile>().FirstOrDefaultAsync(row => row.Id == accountId, cancellationToken);

	/// <inheritdoc />
	public Task<WeightGoal?> FindGoalAsync(AccountId accountId, CancellationToken cancellationToken) =>
		dbContext.Set<WeightGoal>().FirstOrDefaultAsync(row => row.Id == accountId, cancellationToken);

	/// <inheritdoc />
	public Task<HealthCheckIn?> FindCheckInAsync(AccountId accountId, CancellationToken cancellationToken) =>
		dbContext.Set<HealthCheckIn>().FirstOrDefaultAsync(row => row.Id == accountId, cancellationToken);

	/// <inheritdoc />
	public void Add(HealthProfile profile) =>
		dbContext.Add(profile);

	/// <inheritdoc />
	public void Add(WeightGoal goal) =>
		dbContext.Add(goal);

	/// <inheritdoc />
	public void Add(HealthCheckIn checkIn) =>
		dbContext.Add(checkIn);

	/// <inheritdoc />
	public void Remove(WeightGoal goal) =>
		dbContext.Remove(goal);
	#endregion
}
