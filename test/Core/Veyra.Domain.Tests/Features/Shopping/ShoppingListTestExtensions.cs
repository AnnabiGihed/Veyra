namespace Veyra.Domain.Tests.Features.Shopping;

using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shortens the purchases of tests whose person saw the line as the list holds it.
/// </summary>
internal static class ShoppingListTestExtensions
{
	#region Internal Methods
	/// <summary>
	/// Buys a line as it is shown now.
	/// </summary>
	/// <param name="list">The list.</param>
	/// <param name="stableId">A line of the list.</param>
	/// <param name="actualPriceEur">The amount paid.</param>
	/// <param name="now">When it was bought.</param>
	/// <returns>The outcome of <see cref="ShoppingList.Buy"/>.</returns>
	internal static Result BuyAsShown(this ShoppingList list, Guid stableId, decimal? actualPriceEur, DateTimeOffset now)
	{
		var line = list.Lines.Single(candidate => candidate.StableId == stableId);
		return list.Buy(stableId, new SeenLine(line.IngredientId, line.ProductId, line.ToBuy, line.Packs), actualPriceEur, now);
	}
	#endregion
}
