namespace Veyra.Application.Features.Shopping.Complete;

using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Pantry;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Pantry;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Puts the bought lines of a trip into the pantry.
/// </summary>
/// <param name="pantry">The pantry.</param>
/// <param name="clock">The clock.</param>
public sealed class BoughtItemStocker(IPantryRepository pantry, TimeProvider clock)
{
	#region Public Methods
	/// <summary>
	/// Stages the bought lines as stock: an undated item of the same identity and unit grows, otherwise one is added.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="lines">The lines of the trip.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>Success, or why an item refused the amount.</returns>
	public async Task<Result> StockAsync(AccountId accountId, IReadOnlyCollection<ShoppingLine> lines, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(lines);
		var items = (await pantry.ListAllAsync(accountId, cancellationToken).ConfigureAwait(false)).ToList();
		foreach (var line in lines.Where(line => line.IsChecked))
		{
			var bought = line.Bought();
			if (bought <= 0)
			{
				continue;
			}

			var stored = items.Find(item => item.ExpiresOn is null
				&& item.Unit == line.Unit
				&& item.IngredientId == line.IngredientId
				&& (line.IngredientId is not null || string.Equals(item.Name, line.Name, StringComparison.OrdinalIgnoreCase)));
			if (stored is not null)
			{
				var grown = stored.Adjust(bought, AdjustmentReason.Bought, clock.GetUtcNow());
				if (grown.IsFailure)
				{
					return grown;
				}

				continue;
			}

			var details = new PantryItemDetails(line.IngredientId, line.IngredientId is null ? Short(line.Name) : null, bought, line.Unit, null, StorageFor(line.Aisle));
			var created = PantryItem.Create(accountId, details, AdjustmentReason.Bought, clock.GetUtcNow());
			if (created.IsFailure)
			{
				return Result.Failure(created.Error, created.ResultExceptionType);
			}

			pantry.Add(created.Value);
			items.Add(created.Value);
		}

		return Result.Success();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Guesses where a bought item is kept; the person can change it.
	/// </summary>
	/// <param name="aisle">The aisle.</param>
	/// <returns>The storage.</returns>
	private static StorageKind StorageFor(Aisle aisle) => aisle switch
	{
		Aisle.Dairy or Aisle.Meat or Aisle.Fish => StorageKind.Refrigerated,
		Aisle.Frozen => StorageKind.Frozen,
		_ => StorageKind.Ambient,
	};

	/// <summary>
	/// Cuts a line name to the length of a pantry name.
	/// </summary>
	/// <param name="name">The name.</param>
	/// <returns>The shortened name.</returns>
	private static string Short(string name) =>
		name.Length <= PantryItemDetails.MaximumNameLength ? name : name[..PantryItemDetails.MaximumNameLength];
	#endregion
}
