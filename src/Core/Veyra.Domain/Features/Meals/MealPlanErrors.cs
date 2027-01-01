namespace Veyra.Domain.Features.Meals;

using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Lists the failures of meal planning.
/// </summary>
public static class MealPlanErrors
{
	#region Static Instances
	/// <summary>
	/// Preferences cannot be saved as given.
	/// </summary>
	public static readonly Error PreferencesInvalid = new("Meals.Preferences.Invalid", "Use one to twelve servings, at least one meal, a repetition limit of one to seven and known values.");

	/// <summary>
	/// The preferences changed since they were read.
	/// </summary>
	public static readonly Error PreferencesVersionMismatch = new("Meals.Preferences.VersionMismatch", "The preferences changed; read them again.");

	/// <summary>
	/// A week starts on Monday.
	/// </summary>
	public static readonly Error NotAMonday = new("Meals.Plan.NotAMonday", "A week starts on a Monday.");

	/// <summary>
	/// No plan answers the request.
	/// </summary>
	public static readonly Error NotFound = new("Meals.Plan.NotFound", "There is no such meal plan.");

	/// <summary>
	/// The slot is not part of the plan.
	/// </summary>
	public static readonly Error SlotNotFound = new("Meals.Plan.SlotNotFound", "The meal is not part of this plan.");

	/// <summary>
	/// Only a proposal can be confirmed.
	/// </summary>
	public static readonly Error NotProposed = new("Meals.Plan.NotProposed", "The plan is not an open proposal.");

	/// <summary>
	/// The plan changed since it was read.
	/// </summary>
	public static readonly Error VersionMismatch = new("Meals.Plan.VersionMismatch", "The plan changed; read it again.");

	/// <summary>
	/// The inputs of a proposal changed.
	/// </summary>
	public static readonly Error InputsChanged = new("Meals.Plan.InputsChanged", "Preferences, targets or recipes changed; make a new proposal.");

	/// <summary>
	/// The recipe cannot take the place in the plan.
	/// </summary>
	public static readonly Error RecipeNotSuitable = new("Meals.Plan.RecipeNotSuitable", "The recipe does not fit this meal and your preferences.");

	/// <summary>
	/// A meal of a day gone by is a record.
	/// </summary>
	public static readonly Error PastMeal = new("Meals.Plan.PastMeal", "A meal of a day gone by cannot change.");

	/// <summary>
	/// A week gone by is a record.
	/// </summary>
	public static readonly Error PastWeek = new("Meals.Plan.PastWeek", "A week gone by cannot be planned.");

	/// <summary>
	/// The plan in force changed after the proposal was made.
	/// </summary>
	public static readonly Error ActivePlanChanged = new("Meals.Plan.ActivePlanChanged", "The plan in force changed; make a new proposal.");

	/// <summary>
	/// Confirming would rewrite days gone by.
	/// </summary>
	public static readonly Error DaysPassed = new("Meals.Plan.DaysPassed", "Days have passed since this proposal; make a new one.");
	#endregion
}
