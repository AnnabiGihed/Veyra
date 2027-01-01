namespace Veyra.ApiService.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the trip window of a list.
/// </summary>
public sealed record CreateShoppingListRequest
{
	#region Properties
	/// <summary>
	/// Gets the first day.
	/// </summary>
	public required DateOnly From { get; init; }

	/// <summary>
	/// Gets the last day.
	/// </summary>
	public required DateOnly To { get; init; }
	#endregion
}
