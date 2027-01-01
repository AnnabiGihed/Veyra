namespace Veyra.Application.Features.Meals.Regenerate;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Plans every meal of the week in force again, except the kept ones.
/// </summary>
/// <param name="Monday">The first day.</param>
/// <param name="Seed">Asks for another choice.</param>
/// <param name="ExpectedRevision">The revision the person saw.</param>
public sealed record RegenerateMealPlanCommand(DateOnly Monday, int Seed, int ExpectedRevision) : ICommand<MealPlanView>;
