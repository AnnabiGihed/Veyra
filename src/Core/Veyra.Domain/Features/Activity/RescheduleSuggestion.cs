namespace Veyra.Domain.Features.Activity;

using System;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : A free day proposed for a missed slot.
/// </summary>
/// <param name="PlanId">The missed slot.</param>
/// <param name="MissedOn">The date it was missed.</param>
/// <param name="SuggestedOn">The free day.</param>
public sealed record RescheduleSuggestion(Guid PlanId, DateOnly MissedOn, DateOnly SuggestedOn);
