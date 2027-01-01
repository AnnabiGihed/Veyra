namespace Veyra.Application.Features.Health;

using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Describes the health records a request has staged but not yet saved, so that eligibility is judged on the
///               state after the save.
/// </summary>
/// <param name="Profile">The profile as it will be saved, or null when unchanged.</param>
/// <param name="AddedWeights">The weights to be added.</param>
/// <param name="RemovedWeight">The weight to be removed.</param>
public sealed record HealthChange(
	HealthProfile? Profile = null,
	IReadOnlyList<WeightEntry>? AddedWeights = null,
	WeightEntryId? RemovedWeight = null);
