namespace Veyra.Application.Tests.Features.Setup;

using Veyra.Application.Features.Meals;
using Veyra.Application.Features.Scheduling;
using Veyra.Application.Features.Shopping;
using Veyra.Application.Features.Sleep;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Meals;
using Veyra.Domain.Features.Scheduling;
using Veyra.Domain.Features.Shopping;
using Veyra.Domain.Features.Sleep;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Fails the test when the data of a feature that is off is read.
/// </summary>
internal sealed class NoReads : ISleepProfileRepository, ISchedulePlanRepository, IMealPreferencesRepository, IShoppingPreferencesRepository
{
	#region ISleepProfileRepository Implementation
	/// <inheritdoc />
	Task<SleepProfile?> ISleepProfileRepository.FindAsync(AccountId accountId, CancellationToken cancellationToken) => throw new NotSupportedException();

	/// <inheritdoc />
	public void Add(SleepProfile profile) => throw new NotSupportedException();
	#endregion

	#region ISchedulePlanRepository Implementation
	/// <inheritdoc />
	public Task<SchedulePlan?> FindActiveAsync(AccountId accountId, CancellationToken cancellationToken) => throw new NotSupportedException();

	/// <inheritdoc />
	public Task<IReadOnlyList<SchedulePlan>> ListCoveringAsync(AccountId accountId, DateOnly firstDate, DateOnly lastDate, CancellationToken cancellationToken) =>
		throw new NotSupportedException();

	/// <inheritdoc />
	public void Add(SchedulePlan plan) => throw new NotSupportedException();

	/// <inheritdoc />
	public Task<SchedulePlan?> FindLatestWithOccurrenceAsync(AccountId accountId, Guid stableId, CancellationToken cancellationToken) =>
		throw new NotSupportedException();
	#endregion

	#region IMealPreferencesRepository Implementation
	/// <inheritdoc />
	Task<MealPreferences?> IMealPreferencesRepository.FindAsync(AccountId accountId, CancellationToken cancellationToken) => throw new NotSupportedException();

	/// <inheritdoc />
	public void Add(MealPreferences preferences) => throw new NotSupportedException();
	#endregion

	#region IShoppingPreferencesRepository Implementation
	/// <inheritdoc />
	Task<ShoppingPreferences?> IShoppingPreferencesRepository.FindAsync(AccountId accountId, CancellationToken cancellationToken) => throw new NotSupportedException();

	/// <inheritdoc />
	public void Add(ShoppingPreferences preferences) => throw new NotSupportedException();
	#endregion
}
