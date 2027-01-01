namespace Veyra.Domain.Features.Activity;

using System.Collections.Generic;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : What the rescheduling looks at.
/// </summary>
/// <param name="Plans">The weekly slots.</param>
/// <param name="Sessions">The done activities around the day.</param>
/// <param name="Pauses">The pauses.</param>
public sealed record ActivityWeek(
	IReadOnlyList<ActivityPlan> Plans,
	IReadOnlyList<ActivitySession> Sessions,
	IReadOnlyList<ActivityPause> Pauses);
