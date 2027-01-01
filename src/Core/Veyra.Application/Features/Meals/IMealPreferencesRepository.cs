namespace Veyra.Application.Features.Meals;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores the meal preferences of one account.
/// </summary>
public interface IMealPreferencesRepository
{
	#region Methods
	/// <summary>
	/// Finds the preferences.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked preferences, or null.</returns>
	Task<MealPreferences?> FindAsync(AccountId accountId, CancellationToken cancellationToken);

	/// <summary>
	/// Stages new preferences.
	/// </summary>
	/// <param name="preferences">The preferences.</param>
	void Add(MealPreferences preferences);
	#endregion
}
