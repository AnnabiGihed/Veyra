namespace Veyra.ApiService.Features.Catalog;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a food.
/// </summary>
public sealed record SaveFoodRequest
{
	#region Properties
	/// <summary>
	/// Gets what is recorded.
	/// </summary>
	[Required]
	public required FoodDetails Details { get; init; }

	/// <summary>
	/// Gets the version that was read, for a change.
	/// </summary>
	public int? ExpectedVersion { get; init; }
	#endregion
}
