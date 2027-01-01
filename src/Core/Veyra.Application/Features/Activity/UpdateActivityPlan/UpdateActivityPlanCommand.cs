namespace Veyra.Application.Features.Activity.UpdateActivityPlan;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Activity;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Changes a weekly slot.
/// </summary>
/// <param name="Id">The slot.</param>
/// <param name="Slot">The new content.</param>
/// <param name="ExpectedVersion">The version that was read.</param>
public sealed record UpdateActivityPlanCommand(
	Guid Id,
	ActivitySlot Slot,
	int ExpectedVersion) : ICommand<ActivityPlanView>;
