namespace Veyra.Application.Features.Activity.ListActivityPlans;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Asks for the weekly slots.
/// </summary>
public sealed record ListActivityPlansQuery : IQuery<IReadOnlyList<ActivityPlanView>>;
