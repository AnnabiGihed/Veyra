namespace Veyra.Application.Features.Meals;

using System.Globalization;
using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Health;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Health;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Collects everything a week of meals is planned from.
/// </summary>
/// <param name="preferences">The preferences.</param>
/// <param name="recipes">The recipes.</param>
/// <param name="catalog">The ingredients and language.</param>
/// <param name="targets">Finds the target planning may use.</param>
/// <param name="guidance">The professional guidance.</param>
/// <param name="calendar">Tells which day it is for the person, so that days gone by stay as they are.</param>
/// <param name="policyGate">The health policy.</param>
public sealed class MealInputReader(
	IMealPreferencesRepository preferences,
	IRecipeRepository recipes,
	CatalogReader catalog,
	MealTargetReader targets,
	IGuidanceRepository guidance,
	AccountCalendar calendar,
	IHealthPolicyGate policyGate)
{
	#region Public Methods
	/// <summary>
	/// Reads the inputs of one week.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="monday">The first day.</param>
	/// <param name="kept">The meals that exist, whose recipe versions must be known.</param>
	/// <param name="seed">The planner seed.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The inputs, or a conflict when no health policy may be used.</returns>
	public async Task<Result<MealInputs>> ReadAsync(
		AccountId accountId,
		DateOnly monday,
		IReadOnlyList<PlannedMeal> kept,
		int seed,
		CancellationToken cancellationToken)
	{
		var policy = policyGate.Current();
		if (policy.IsFailure)
		{
			return policy.ForwardFailure<MealInputs>();
		}

		var own = await preferences.FindAsync(accountId, cancellationToken).ConfigureAwait(false) ?? MealPreferences.Create(accountId);
		var records = await guidance.ListAsync(accountId, cancellationToken).ConfigureAwait(false);
		var target = await targets.ActiveAsync(accountId, cancellationToken).ConfigureAwait(false);
		var ingredients = await catalog.PublishedIngredientsAsync(cancellationToken).ConfigureAwait(false);
		var offered = await recipes.ListForAsync(accountId, cancellationToken).ConfigureAwait(false);
		var rules = PersonalDietaryRules.From(own, records);
		var today = await calendar.TodayAsync(accountId, cancellationToken).ConfigureAwait(false);
		var input = new PlannerInput(
			monday,
			own.Details,
			rules,
			Versions(offered, kept),
			ingredients,
			Goal(target, HealthReader.LimitsOf(records)),
			new Dictionary<Guid, decimal>(),
			new Dictionary<Guid, decimal>(),
			seed,
			kept)
		{
			FirstOpenDate = today,
		};
		var language = await catalog.LanguageAsync(accountId, cancellationToken).ConfigureAwait(false);
		return new MealInputs(input, MarkOf(own, target, records, policy.Value), policy.Value, language, today);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Takes the version on offer of every recipe and the older versions that kept meals use.
	/// </summary>
	/// <param name="all">The recipes of the person and the shared ones.</param>
	/// <param name="kept">The kept meals.</param>
	/// <returns>The versions in a stable order.</returns>
	private static List<PlannerRecipe> Versions(IReadOnlyList<Recipe> all, IReadOnlyList<PlannedMeal> kept) =>
	[
		.. all.OrderBy(recipe => recipe.Id.Value).SelectMany(recipe => recipe.Versions
			.Where(version => (recipe.Status == CatalogStatus.Published && version.Number == recipe.CurrentNumber)
				|| kept.Any(meal => meal.RecipeId == recipe.Id.Value && meal.RecipeVersion == version.Number))
			.OrderByDescending(version => version.Number)
			.Select(version => new PlannerRecipe(
				recipe.Id.Value,
				version.Number,
				recipe.Status == CatalogStatus.Published && version.Number == recipe.CurrentNumber,
				version.Content,
				recipe.Status == CatalogStatus.Withdrawn))),
	];

	/// <summary>
	/// Takes the confirmed target within the limits of professional guidance.
	/// </summary>
	/// <param name="target">The target, or null.</param>
	/// <param name="limits">The guidance limits.</param>
	/// <returns>The daily goal.</returns>
	private static DailyNutritionGoal Goal(NutritionTarget? target, GuidanceLimits limits)
	{
		var kcal = target?.Kcal ?? limits.MaxKcal ?? limits.MinKcal;
		if (kcal is { } energy)
		{
			kcal = Math.Max(Math.Min(energy, limits.MaxKcal ?? energy), limits.MinKcal ?? 0);
		}

		var protein = Math.Max(target?.ProteinGrams ?? 0, limits.MinProteinGrams ?? 0);
		return new DailyNutritionGoal(kcal, protein > 0 ? protein : null);
	}

	/// <summary>
	/// Names the versions of everything a proposal depends on besides recipes, which are checked meal by meal.
	/// </summary>
	/// <param name="own">The preferences.</param>
	/// <param name="target">The target.</param>
	/// <param name="records">The guidance.</param>
	/// <param name="applicable">The policy.</param>
	/// <returns>The mark.</returns>
	private static string MarkOf(MealPreferences own, NutritionTarget? target, IReadOnlyList<ProfessionalGuidance> records, ApplicablePolicy applicable)
	{
		var applied = records.Where(record => record.InForce is not null)
			.OrderBy(record => record.Id.Value)
			.Select(record => string.Create(CultureInfo.InvariantCulture, $"{record.Id.Value:N}:{record.AppliedRevision}"));
		return string.Create(
			CultureInfo.InvariantCulture,
			$"{own.Version}|{target?.Id.Value:N}|{string.Join(';', applied)}|{applicable.Policy.Version}");
	}
	#endregion
}
