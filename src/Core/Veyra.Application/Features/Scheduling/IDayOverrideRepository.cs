namespace Veyra.Application.Features.Scheduling;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the overrides of dates; every read is limited to one account.
/// </summary>
public interface IDayOverrideRepository
{
	#region Methods
	/// <summary>
	/// Lists the overrides of a range of dates.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="firstDate">The first date.</param>
	/// <param name="lastDate">The last date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The overrides by date.</returns>
	Task<IReadOnlyList<DayOverride>> ListAsync(AccountId accountId, DateOnly firstDate, DateOnly lastDate, CancellationToken cancellationToken);

	/// <summary>
	/// Finds the override of a date.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="day">The date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked override, or <see langword="null"/>.</returns>
	Task<DayOverride?> FindAsync(AccountId accountId, DateOnly day, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a new override.
	/// </summary>
	/// <param name="dayOverride">The override.</param>
	void Add(DayOverride dayOverride);

	/// <summary>
	/// Stages the removal of an override.
	/// </summary>
	/// <param name="dayOverride">The override.</param>
	void Remove(DayOverride dayOverride);
	#endregion
}
