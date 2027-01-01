namespace Veyra.Application.Features.Scheduling.GetPlan;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;
using Veyra.Domain.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the plan in force.
/// </summary>
public sealed record GetPlanQuery() : IQuery<PlanView>;
