namespace Veyra.Application.Features.Activity.CreateActivityPlan;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Plans a weekly slot.
/// </summary>
/// <param name="Slot">The slot.</param>
public sealed record CreateActivityPlanCommand(
	ActivitySlot Slot) : ICommand<ActivityPlanView>;
