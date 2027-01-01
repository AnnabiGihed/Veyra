namespace Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The effect of a draft on the targets.
/// </summary>
/// <param name="IsWithinBounds">Whether the app can apply the limits.</param>
/// <param name="Current">The candidate as things are.</param>
/// <param name="WithGuidance">What the plan looks like with the guidance applied.</param>
public sealed record GuidancePreview(
	bool IsWithinBounds,
	TargetCandidate Current,
	TargetCandidate? WithGuidance);
