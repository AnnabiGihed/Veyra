namespace Veyra.Application.Features.Meals.ProposePlan;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Proposes the meals of one week.
/// </summary>
/// <param name="Monday">The first day.</param>
/// <param name="Seed">Asks for another choice between nearly equal recipes.</param>
public sealed record ProposeMealPlanCommand(DateOnly Monday, int Seed) : ICommand<MealPlanView>;
