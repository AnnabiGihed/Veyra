namespace Veyra.Application.Features.Meals;

using Veyra.Application.Features.Health;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds what planning and showing a week needs.
/// </summary>
/// <param name="Input">The planner input.</param>
/// <param name="Mark">A mark of the preferences, target, guidance and policy.</param>
/// <param name="Policy">The usable health policy.</param>
/// <param name="Language">The language of the person.</param>
/// <param name="Today">Today where the person lives.</param>
public sealed record MealInputs(PlannerInput Input, string Mark, ApplicablePolicy Policy, AppLanguage Language, DateOnly Today);
