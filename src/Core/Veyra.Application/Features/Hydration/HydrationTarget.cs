namespace Veyra.Application.Features.Hydration;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The water target of one day.
/// </summary>
/// <param name="TargetMl">The target.</param>
/// <param name="IsOwnTarget">Whether the person set it.</param>
/// <param name="PolicyVersion">The policy of a calculated target.</param>
/// <param name="IsReviewed">Whether that policy was approved.</param>
public sealed record HydrationTarget(
	int TargetMl,
	bool IsOwnTarget,
	string? PolicyVersion,
	bool? IsReviewed);
