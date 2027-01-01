namespace Veyra.ApiService.Features.Health;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries a new version of advice.
/// </summary>
public sealed record ReviseGuidanceRequest
{
	#region Properties
	/// <summary>
	/// Gets the advice.
	/// </summary>
	[Required]
	public required GuidanceRequest Content { get; init; }

	/// <summary>
	/// Gets the version that was read.
	/// </summary>
	[Required]
	public required int ExpectedVersion { get; init; }
	#endregion
}
