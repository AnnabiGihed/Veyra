namespace Veyra.Application.Features.Meals.SavePreferences;

using Pivot.Framework.Application.Abstractions.Messaging.Commands;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Saves the meal preferences.
/// </summary>
/// <param name="Details">The preferences.</param>
/// <param name="ExpectedVersion">The version that was read, zero for the first save.</param>
public sealed record SaveMealPreferencesCommand(MealPreferenceDetails Details, int ExpectedVersion) : ICommand<MealPreferencesView>;
