namespace Veyra.Shared.Screens;

using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows the shopping list with offline check-off, the basket comparison and the end of a trip.
/// </summary>
public partial class Shopping
{
	#region Private Helpers
	/// <summary>
	/// Lists the substitutes to offer. The original ingredient is also among them, but it has its own button to go back.
	/// </summary>
	/// <param name="line">The shopping line.</param>
	/// <returns>The substitutes without the original ingredient; empty when there are none.</returns>
	private static List<IngredientNameView> Offered(ShoppingLineView line) =>
		line.Substitutes.Where(item => item.Id != line.ReplacedIngredient?.Id).ToList();

	/// <summary>
	/// Writes an amount of money the way the chosen language does.
	/// </summary>
	/// <param name="amount">The amount in euros.</param>
	/// <returns>The amount with its currency sign.</returns>
	private string Euros(decimal amount) => amount.ToString("C", Words.Culture);

	/// <summary>
	/// Names a line together with the amount that is still to buy.
	/// </summary>
	/// <param name="line">The shopping line.</param>
	/// <returns>The name, amount and unit.</returns>
	private string Named(ShoppingLineView line) => $"{line.Name}, {Amount(line.ToBuy)} {N(line.Unit)}";

	/// <summary>
	/// Names a line for a screen reader. A bought line and the rest of the same ingredient can stand side by side, so the
	/// label also says which one is bought.
	/// </summary>
	/// <param name="line">The shopping line.</param>
	/// <returns>The spoken label.</returns>
	private string Spoken(ShoppingLineView line) => Model.IsChecked(line) ? $"{Named(line)}, {T("Shopping.AlreadyBought")}" : Named(line);
	#endregion
}
