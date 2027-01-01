namespace Veyra.Application.Features.Catalog;

using Veyra.Application.Features.Accounts.Abstractions;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads what several use cases need from the catalogue: ingredients and the language of a person.
/// </summary>
/// <param name="ingredients">The ingredients.</param>
/// <param name="accounts">The accounts.</param>
public sealed class CatalogReader(IIngredientRepository ingredients, IAccountRepository accounts)
{
	#region Public Methods
	/// <summary>
	/// Reads every ingredient, whatever its status, so that what already refers to one can still be named and measured.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The details by ingredient identifier.</returns>
	public async Task<IReadOnlyDictionary<Guid, IngredientDetails>> AllIngredientsAsync(CancellationToken cancellationToken) =>
		ById(await ingredients.ListAllAsync(cancellationToken).ConfigureAwait(false));

	/// <summary>
	/// Reads the published ingredients, the only ones offered for a new choice.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The details by ingredient identifier.</returns>
	public async Task<IReadOnlyDictionary<Guid, IngredientDetails>> PublishedIngredientsAsync(CancellationToken cancellationToken)
	{
		var all = await ingredients.ListAllAsync(cancellationToken).ConfigureAwait(false);
		return ById(all.Where(ingredient => ingredient.Status == CatalogStatus.Published));
	}

	/// <summary>
	/// Reads the language of an account.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The language; English when the account is unknown.</returns>
	public async Task<AppLanguage> LanguageAsync(AccountId accountId, CancellationToken cancellationToken)
	{
		var account = await accounts.FindByIdAsync(accountId, cancellationToken).ConfigureAwait(false);
		return account?.Language ?? AppLanguage.English;
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Indexes ingredients by their identifier.
	/// </summary>
	/// <param name="found">The ingredients.</param>
	/// <returns>The details by ingredient identifier.</returns>
	private static Dictionary<Guid, IngredientDetails> ById(IEnumerable<Ingredient> found) =>
		found.ToDictionary(ingredient => ingredient.Id.Value, ingredient => ingredient.Details);
	#endregion
}
