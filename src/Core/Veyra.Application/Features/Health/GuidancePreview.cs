namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : The effect of a draft on the targets.
/// </summary>
/// <param name="IsWithinBounds">Whether the app can apply the limits.</param>
/// <param name="Current">The candidate as things are.</param>
/// <param name="WithGuidance">The candidate with the newest version applied, only within bounds.</param>
public sealed record GuidancePreview(
	bool IsWithinBounds,
	TargetCandidate Current,
	TargetCandidate? WithGuidance);
