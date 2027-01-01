namespace Veyra.ApiService.Features.Shopping;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the version of the list that was read.
/// </summary>
public sealed record ShoppingVersionRequest
{
	#region Properties
	/// <summary>
	/// Gets the version that was read.
	/// </summary>
	public required int ExpectedVersion { get; init; }
	#endregion
}
