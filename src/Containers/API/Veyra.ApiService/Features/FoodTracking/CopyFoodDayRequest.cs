namespace Veyra.ApiService.Features.FoodTracking;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a replayable copy of a day.
/// </summary>
public sealed record CopyFoodDayRequest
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
	/// Gets the day to copy; omitted takes the day before.
	/// </summary>
	public DateOnly? From { get; init; }

	/// <summary>
	/// Gets the only meal to copy; omitted copies all.
	/// </summary>
	public MealKind? Meal { get; init; }
	#endregion
}
