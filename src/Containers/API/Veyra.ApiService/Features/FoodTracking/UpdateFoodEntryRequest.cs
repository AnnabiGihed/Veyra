namespace Veyra.ApiService.Features.FoodTracking;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Changes the amount of an entry.
/// </summary>
public sealed record UpdateFoodEntryRequest
{
	#region Properties
	/// <summary>
	/// Gets the new amount.
	/// </summary>
	[Required]
	public required decimal Quantity { get; init; }

	/// <summary>
	/// Gets the version that was read.
	/// </summary>
	[Required]
	public required int ExpectedVersion { get; init; }
	#endregion
}
