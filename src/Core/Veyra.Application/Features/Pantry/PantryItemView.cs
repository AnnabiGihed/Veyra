namespace Veyra.Application.Features.Pantry;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a stored item.
/// </summary>
/// <param name="Id">The item.</param>
/// <param name="IngredientId">The ingredient, or nothing for a free name.</param>
/// <param name="Name">The name in the language of the person.</param>
/// <param name="Quantity">The stored amount.</param>
/// <param name="Unit">The unit of the amount.</param>
/// <param name="ExpiresOn">The last day of use.</param>
/// <param name="Storage">Where it is kept.</param>
/// <param name="Version">The version to send with a change.</param>
public sealed record PantryItemView(Guid Id, Guid? IngredientId, string Name, decimal Quantity, QuantityUnit Unit, DateOnly? ExpiresOn, StorageKind Storage, int Version)
{
	#region Factory Methods
	/// <summary>
	/// Shows an item.
	/// </summary>
	/// <param name="item">The item.</param>
	/// <param name="ingredients">The catalogue ingredients.</param>
	/// <param name="language">The language of the person.</param>
	/// <returns>The view.</returns>
	public static PantryItemView From(PantryItem item, IReadOnlyDictionary<Guid, IngredientDetails> ingredients, AppLanguage language)
	{
		ArgumentNullException.ThrowIfNull(item);
		ArgumentNullException.ThrowIfNull(ingredients);
		var name = item.IngredientId is { } id
			? ingredients.GetValueOrDefault(id)?.Name.For(language) ?? string.Empty
			: item.Name ?? string.Empty;
		return new(item.Id.Value, item.IngredientId, name, item.Quantity, item.Unit, item.ExpiresOn, item.Storage, item.Version);
	}
	#endregion
}
