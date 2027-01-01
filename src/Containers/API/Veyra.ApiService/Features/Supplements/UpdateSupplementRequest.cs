namespace Veyra.ApiService.Features.Supplements;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a changed item.
/// </summary>
public sealed record UpdateSupplementRequest
{
	#region Properties
	/// <summary>
	/// Gets the item.
	/// </summary>
	[Required]
	public required SupplementRequest Item { get; init; }

	/// <summary>
	/// Gets the version that was read.
	/// </summary>
	[Required]
	public required int ExpectedVersion { get; init; }
	#endregion
}
