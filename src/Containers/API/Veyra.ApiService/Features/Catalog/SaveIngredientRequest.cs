namespace Veyra.ApiService.Features.Catalog;

using System.ComponentModel.DataAnnotations;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries an ingredient.
/// </summary>
public sealed record SaveIngredientRequest
{
	#region Properties
	/// <summary>
	/// Gets what is recorded.
	/// </summary>
	[Required]
	public required IngredientDetails Details { get; init; }

	/// <summary>
	/// Gets the version that was read, for a change.
	/// </summary>
	public int? ExpectedVersion { get; init; }
	#endregion
}
