namespace Veyra.Application.Features.Meals.GetPreferences;

using Pivot.Framework.Application.Abstractions.Messaging.Queries;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the meal preferences.
/// </summary>
public sealed record GetMealPreferencesQuery : IQuery<MealPreferencesView>;
