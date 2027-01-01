namespace Veyra.Application.Features.Hydration;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Hydration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores drinks and water settings; every read is limited to one account.
/// </summary>
public interface IHydrationRepository
{
	#region Methods
	/// <summary>
	/// Finds the settings.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The settings, or null.</returns>
	Task<HydrationSettings?> FindSettingsAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the drinks of a period in time order.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="firstDate">The first date.</param>
	/// <param name="lastDate">The last date.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The drinks.</returns>
	Task<IReadOnlyList<WaterEntry>> ListAsync(AccountId accountId, DateOnly firstDate, DateOnly lastDate, CancellationToken cancellationToken);

	/// <summary>
	/// Finds one drink.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="id">The drink.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The drink, or null when it is not one of this account.</returns>
	Task<WaterEntry?> FindAsync(AccountId accountId, WaterEntryId id, CancellationToken cancellationToken);

	/// <summary>
	/// Stages a drink.
	/// </summary>
	/// <param name="entry">The drink.</param>
	void Add(WaterEntry entry);

	/// <summary>
	/// Stages new settings.
	/// </summary>
	/// <param name="settings">The settings.</param>
	void Add(HydrationSettings settings);

	/// <summary>
	/// Stages a removal.
	/// </summary>
	/// <param name="entry">The drink.</param>
	void Remove(WaterEntry entry);
	#endregion
}
