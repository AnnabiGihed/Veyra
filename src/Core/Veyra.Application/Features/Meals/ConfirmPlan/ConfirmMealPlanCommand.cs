namespace Veyra.Application.Features.Meals.ConfirmPlan;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Puts a proposal in force.
/// </summary>
/// <param name="Id">The proposal.</param>
/// <param name="ExpectedVersion">The version the person saw.</param>
public sealed record ConfirmMealPlanCommand(Guid Id, int ExpectedVersion) : ICommand<MealPlanView>;
