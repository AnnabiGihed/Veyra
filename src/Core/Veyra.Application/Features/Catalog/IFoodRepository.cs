namespace Veyra.Application.Features.Catalog;

using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Stores shared and custom foods.
/// </summary>
public interface IFoodRepository
{
	#region Methods
	/// <summary>
	/// Finds one food, whoever owns it; callers check who may see it.
	/// </summary>
	/// <param name="id">The food.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The tracked food, or null.</returns>
	Task<Food?> FindAsync(FoodId id, CancellationToken cancellationToken);

	/// <summary>
	/// Finds the food a person sees under a barcode: their own first, else the published shared one.
	/// </summary>
	/// <param name="barcode">The code.</param>
	/// <param name="viewer">The person.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The food, or null.</returns>
	Task<Food?> FindByBarcodeAsync(string barcode, AccountId viewer, CancellationToken cancellationToken);

	/// <summary>
	/// Checks whether another food of the same owner, or another shared one, has a barcode.
	/// </summary>
	/// <param name="barcode">The code.</param>
	/// <param name="owner">The owner, or null for shared foods.</param>
	/// <param name="except">The food being saved.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns><see langword="true"/> when the code is taken.</returns>
	Task<bool> IsBarcodeTakenAsync(string barcode, AccountId? owner, FoodId except, CancellationToken cancellationToken);

	/// <summary>
	/// Searches foods.
	/// </summary>
	/// <param name="search">The search.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>One page.</returns>
	Task<PageResult<Food>> SearchAsync(CatalogSearch search, CancellationToken cancellationToken);

	/// <summary>
	/// Lists one page of the entries an account created.
	/// </summary>
	/// <param name="owner">The account.</param>
	/// <param name="page">The page, from 1.</param>
	/// <param name="pageSize">The number of items on a page.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The page.</returns>
	Task<PageResult<Food>> ListOwnAsync(AccountId owner, int page, int pageSize, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the foods everyone shares, whatever their status, without tracking them.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The shared foods.</returns>
	Task<IReadOnlyList<Food>> ListSharedAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Stages a new food.
	/// </summary>
	/// <param name="food">The food.</param>
	void Add(Food food);

	/// <summary>
	/// Stages the removal of a custom food.
	/// </summary>
	/// <param name="food">The food.</param>
	void Remove(Food food);
	#endregion
}
