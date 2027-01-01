namespace Veyra.Application.Features.Meals.ChangeSlot;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Changes one meal of the week in force, which gives a new revision.
/// </summary>
/// <param name="Monday">The first day.</param>
/// <param name="StableId">The meal.</param>
/// <param name="Action">What to do.</param>
/// <param name="RecipeId">The recipe to swap to.</param>
/// <param name="ExpectedRevision">The revision the person saw.</param>
public sealed record ChangeMealSlotCommand(DateOnly Monday, Guid StableId, SlotAction Action, Guid? RecipeId, int ExpectedRevision) : ICommand<MealPlanView>;
