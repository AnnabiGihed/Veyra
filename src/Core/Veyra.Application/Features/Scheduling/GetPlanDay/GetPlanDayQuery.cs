namespace Veyra.Application.Features.Scheduling.GetPlanDay;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads one date of the plan in force.
/// </summary>
/// <param name="Date">The date.</param>
public sealed record GetPlanDayQuery(DateOnly Date) : IQuery<PlanDayView>;
