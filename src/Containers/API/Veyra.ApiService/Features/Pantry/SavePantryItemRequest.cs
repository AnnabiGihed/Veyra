namespace Veyra.ApiService.Features.Pantry;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Pantry;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a stored item.
/// </summary>
public sealed record SavePantryItemRequest
{
	#region Properties
	/// <summary>
	/// Gets the ingredient; leave empty for a free name.
	/// </summary>
	public Guid? IngredientId { get; init; }

	/// <summary>
	/// Gets the free name.
	/// </summary>
	[StringLength(PantryItemDetails.MaximumNameLength)]
	public string? Name { get; init; }

	/// <summary>
	/// Gets the stored amount.
	/// </summary>
	public required decimal Quantity { get; init; }

	/// <summary>
	/// Gets the unit of the amount.
	/// </summary>
	public required QuantityUnit Unit { get; init; }

	/// <summary>
	/// Gets the last day of use.
	/// </summary>
	public DateOnly? ExpiresOn { get; init; }

	/// <summary>
	/// Gets where it is kept.
	/// </summary>
	public required StorageKind Storage { get; init; }

	/// <summary>
	/// Gets the version that was read; needed to replace an item.
	/// </summary>
	public int? ExpectedVersion { get; init; }
	#endregion
}
