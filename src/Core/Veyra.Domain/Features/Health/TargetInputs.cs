namespace Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Names the inputs a proposal was made from, so that a change is noticed before it is confirmed.
/// </summary>
/// <param name="ProfileVersion">The version of the profile.</param>
/// <param name="WeightEntryId">The latest weight.</param>
/// <param name="GoalRevision">The goal, if any.</param>
/// <param name="GuidanceMark">The applied guidance revisions; empty when none.</param>
public sealed record TargetInputs(int ProfileVersion, Guid WeightEntryId, Guid? GoalRevision, string GuidanceMark);
