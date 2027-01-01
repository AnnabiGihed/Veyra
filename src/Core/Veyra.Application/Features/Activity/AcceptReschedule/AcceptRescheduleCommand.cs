namespace Veyra.Application.Features.Activity.AcceptReschedule;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Accepts the suggested new day for one missed occurrence of a planned activity.
/// </summary>
/// <param name="PlanId">The planned activity.</param>
/// <param name="MissedOn">The day that was missed.</param>
/// <param name="SuggestedOn">The suggested day.</param>
public sealed record AcceptRescheduleCommand(Guid PlanId, DateOnly MissedOn, DateOnly SuggestedOn) : ICommand<ActivityPlanView>;
