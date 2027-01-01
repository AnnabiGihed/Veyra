namespace Veyra.Application.Features.Shopping;

using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.Meals;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Meals;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Applies the dietary rules of a person to the ingredients of a shopping list. The rules count even while the
///               features that record them are off.
/// </summary>
/// <param name="preferences">The meal preferences.</param>
/// <param name="guidance">The professional guidance.</param>
/// <param name="catalog">The ingredients.</param>
public sealed class ShoppingSafety(IMealPreferencesRepository preferences, IGuidanceRepository guidance, CatalogReader catalog)
{
	#region Public Methods
	/// <summary>
	/// Reads the rules of a person.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The rules.</returns>
	public async Task<DietaryRules> RulesAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var own = await preferences.FindAsync(accountId, cancellationToken).ConfigureAwait(false) ?? MealPreferences.Create(accountId);
		var records = await guidance.ListAsync(accountId, cancellationToken).ConfigureAwait(false);
		return PersonalDietaryRules.From(own, records);
	}

	/// <summary>
	/// Reads what is needed to judge ingredients for a person.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The check.</returns>
	public async Task<PersonalCheck> CheckAsync(AccountId accountId, CancellationToken cancellationToken) =>
		new(
			await RulesAsync(accountId, cancellationToken).ConfigureAwait(false),
			await catalog.PublishedIngredientsAsync(cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Finds the substitutes on a list that the person may no longer have.
	/// </summary>
	/// <param name="list">The list.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The refused ingredients.</returns>
	public async Task<IReadOnlySet<Guid>> RefusedAsync(ShoppingList list, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(list);
		var chosen = list.Lines.Where(line => line.ReplacedIngredientId is not null).Select(line => line.IngredientId).OfType<Guid>().ToList();
		if (chosen.Count == 0)
		{
			return new HashSet<Guid>();
		}

		var check = await CheckAsync(list.AccountId, cancellationToken).ConfigureAwait(false);
		return chosen.Where(id => !check.Allows(id)).ToHashSet();
	}
	#endregion
}
