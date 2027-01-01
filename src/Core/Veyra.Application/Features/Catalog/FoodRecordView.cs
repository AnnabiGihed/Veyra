namespace Veyra.Application.Features.Catalog;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Shows a food with every language, for those who may change it.
/// </summary>
/// <param name="Id">The food.</param>
/// <param name="Status">Its status.</param>
/// <param name="Version">The version to send with a change.</param>
/// <param name="Details">What is recorded.</param>
public sealed record FoodRecordView(Guid Id, CatalogStatus Status, int Version, FoodDetails Details)
{
	#region Factory Methods
	/// <summary>
	/// Shows a food.
	/// </summary>
	/// <param name="food">The food.</param>
	/// <returns>The view.</returns>
	public static FoodRecordView From(Food food)
	{
		ArgumentNullException.ThrowIfNull(food);
		return new(food.Id.Value, food.Status, food.Version, food.Details);
	}
	#endregion
}
