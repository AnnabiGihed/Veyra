namespace Veyra.Application.Features.Meals.GetPlan;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads one proposal or revision.
/// </summary>
/// <param name="Id">The revision identifier.</param>
public sealed record GetMealProposalQuery(Guid Id) : IQuery<MealPlanView>;
