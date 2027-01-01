namespace Veyra.Domain.Features.Retail;

using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes a product as sold: its pack and the ingredient it supplies.
/// </summary>
/// <param name="ChainId">The chain of an own brand, or nothing.</param>
/// <param name="Name">The name.</param>
/// <param name="Barcode">The barcode, when it has one.</param>
/// <param name="PackQuantity">The content of one pack.</param>
/// <param name="PackUnit">The unit of the content.</param>
/// <param name="IngredientId">The catalogue ingredient the product supplies, when mapped.</param>
/// <param name="Aisle">Where a shop keeps it.</param>
/// <param name="Source">Where the description comes from.</param>
public sealed record ProductDetails(
	Guid? ChainId,
	string Name,
	string? Barcode,
	decimal PackQuantity,
	QuantityUnit PackUnit,
	Guid? IngredientId,
	Aisle Aisle,
	string Source)
{
	#region Constants
	/// <summary>
	/// The most characters of a product name.
	/// </summary>
	public const int MaximumNameLength = 160;

	/// <summary>
	/// The most characters of the name of the source a product comes from.
	/// </summary>
	public const int MaximumSourceLength = 80;

	/// <summary>
	/// The largest content of one pack, in the pack's unit.
	/// </summary>
	public const int MaximumPackQuantity = 100_000;
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether every value is within its limits.
	/// </summary>
	public bool IsValid =>
		!string.IsNullOrWhiteSpace(Name) && Name.Length <= MaximumNameLength
		&& !string.IsNullOrWhiteSpace(Source) && Source.Length <= MaximumSourceLength
		&& PackQuantity is > 0 and <= MaximumPackQuantity
		&& Enum.IsDefined(PackUnit)
		&& Enum.IsDefined(Aisle)
		&& (Barcode is null || Catalog.Barcode.Create(Barcode).IsSuccess);
	#endregion
}
