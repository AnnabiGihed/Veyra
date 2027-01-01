namespace Veyra.ApiService.Features.FoodTracking;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.FoodTracking;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a replayable entry of something eaten; the server works out the values.
/// </summary>
public sealed record LogFoodRequest
{
	#region Properties
	/// <summary>
	/// Gets the identifier the phone chose.
	/// </summary>
	[Required]
	public required Guid OperationId { get; init; }

	/// <summary>
	/// Gets when the person acted.
	/// </summary>
	[Required]
	public required DateTimeOffset RecordedAtUtc { get; init; }

	/// <summary>
	/// Gets where it comes from.
	/// </summary>
	[Required]
	public required FoodSource Source { get; init; }

	/// <summary>
	/// Gets the food, recipe or planned meal.
	/// </summary>
	public Guid? ReferenceId { get; init; }

	/// <summary>
	/// Gets the amount.
	/// </summary>
	[Required]
	public required decimal Quantity { get; init; }

	/// <summary>
	/// Gets the unit; omitted takes the unit of the source.
	/// </summary>
	public MeasureUnit? Unit { get; init; }

	/// <summary>
	/// Gets the meal.
	/// </summary>
	[Required]
	public required MealKind Meal { get; init; }

	/// <summary>
	/// Gets when it was eaten.
	/// </summary>
	[Required]
	public required DateTimeOffset ConsumedAtUtc { get; init; }

	/// <summary>
	/// Gets the energy of a quick entry, per unit.
	/// </summary>
	public decimal? Kcal { get; init; }

	/// <summary>
	/// Gets the protein of a quick entry, per unit.
	/// </summary>
	public decimal? Protein { get; init; }

	/// <summary>
	/// Gets the name of a quick entry.
	/// </summary>
	[MaxLength(400)]
	public string? Name { get; init; }
	#endregion
}
