namespace Veyra.Application.Features.Shopping;

using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads what the meals in force need. It is the only way the shopping module sees the meals.
/// </summary>
public interface IMealDemandReader
{
	#region Methods
	/// <summary>
	/// Reads the needs of the meals cooked in a window.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="first">The first day.</param>
	/// <param name="last">The last day.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The demand.</returns>
	Task<MealDemand> ReadAsync(AccountId accountId, DateOnly first, DateOnly last, CancellationToken cancellationToken);
	#endregion
}
