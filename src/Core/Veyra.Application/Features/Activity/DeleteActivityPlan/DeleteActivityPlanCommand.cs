namespace Veyra.Application.Features.Activity.DeleteActivityPlan;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Removes a weekly slot.
/// </summary>
/// <param name="Id">The slot.</param>
public sealed record DeleteActivityPlanCommand(
	Guid Id) : ICommand;
