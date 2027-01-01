namespace Veyra.ApiService.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the substitute chosen for a line.
/// </summary>
public sealed record ReplaceShoppingLineRequest
{
	#region Properties
	/// <summary>
	/// Gets the substitute, one of those the line offers.
	/// </summary>
	public required Guid IngredientId { get; init; }

	/// <summary>
	/// Gets the version that was read.
	/// </summary>
	public required int ExpectedVersion { get; init; }
	#endregion
}
