namespace Veyra.Domain.Features.Pantry;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes a stored item: a catalogue ingredient or a free name, how much, until when and where.
/// </summary>
/// <param name="IngredientId">The catalogue ingredient; empty for a free name.</param>
/// <param name="Name">The free name; empty for an ingredient.</param>
/// <param name="Quantity">The amount stored.</param>
/// <param name="Unit">The unit of the amount.</param>
/// <param name="ExpiresOn">The last day of use, when known.</param>
/// <param name="Storage">Where it is kept.</param>
public sealed record PantryItemDetails(Guid? IngredientId, string? Name, decimal Quantity, QuantityUnit Unit, DateOnly? ExpiresOn, StorageKind Storage)
{
	#region Constants
	/// <summary>
	/// The most characters of an item name typed by the user.
	/// </summary>
	public const int MaximumNameLength = 80;

	/// <summary>
	/// The largest quantity a pantry item may hold, in the item's own unit.
	/// </summary>
	public const int MaximumQuantity = 100_000;
	#endregion

	#region Properties
	/// <summary>
	/// Gets a value indicating whether exactly one identity is given and every value is within its limits.
	/// </summary>
	public bool IsValid =>
		(IngredientId is null) != string.IsNullOrWhiteSpace(Name)
		&& !(Name?.Length > MaximumNameLength)
		&& Quantity is >= 0 and <= MaximumQuantity
		&& Enum.IsDefined(Unit)
		&& Enum.IsDefined(Storage);
	#endregion
}
