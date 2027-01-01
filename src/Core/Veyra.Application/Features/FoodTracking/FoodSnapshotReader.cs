namespace Veyra.Application.Features.FoodTracking;

using Pivot.Framework.Domain.Shared;
using Veyra.Application.Features.Catalog;
using Veyra.Application.Features.Meals;
using Veyra.Application.Features.Privacy;
using Veyra.Application.Features.Shared;
using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.FoodTracking;
using Veyra.Domain.Features.Meals;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Freezes what a person logs: name and values per unit, taken from what that person may see.
/// </summary>
/// <param name="foods">The foods.</param>
/// <param name="recipes">The recipes.</param>
/// <param name="plans">The meal plans.</param>
/// <param name="catalog">The ingredients and language.</param>
/// <param name="featureGate">The feature switch.</param>
public sealed class FoodSnapshotReader(
	IFoodRepository foods,
	IRecipeRepository recipes,
	IMealPlanRepository plans,
	CatalogReader catalog,
	IFeatureGate featureGate)
{
	#region Constants
	/// <summary>
	/// The amount catalogue values refer to.
	/// </summary>
	private const decimal CatalogAmount = 100m;

	/// <summary>
	/// The name of a quick entry without one.
	/// </summary>
	private const string QuickAddName = "Quick add";
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the snapshot.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="logged">What was eaten.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The snapshot, or why it cannot be logged.</returns>
	public async Task<Result<FoodSnapshot>> ReadAsync(AccountId accountId, LoggedFood logged, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(logged);
		return logged.Source switch
		{
			FoodSource.QuickAdd => QuickAdd(logged),
			FoodSource.Recipe => await RecipeAsync(accountId, logged, cancellationToken).ConfigureAwait(false),
			FoodSource.PlannedMeal => await PlannedMealAsync(accountId, logged, cancellationToken).ConfigureAwait(false),
			_ => await FoodAsync(accountId, logged, cancellationToken).ConfigureAwait(false),
		};
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Takes typed values.
	/// </summary>
	/// <param name="logged">What was eaten.</param>
	/// <returns>The snapshot, or a validation failure without energy.</returns>
	private static Result<FoodSnapshot> QuickAdd(LoggedFood logged)
	{
		// Refused here as well as by the entry, so that no impossible value enters a calculation.
		if (logged.Kcal is not { } kcal || kcal is < 0 or > FoodEntry.MaximumQuickKcal
			|| logged.Protein is < 0 or > FoodEntry.MaximumQuickProtein
			|| logged.Name?.Length > FoodSnapshot.MaximumNameLength)
		{
			return Result.Failure<FoodSnapshot>(FoodEntryErrors.Invalid);
		}

		var name = string.IsNullOrWhiteSpace(logged.Name) ? QuickAddName : logged.Name;
		var perUnit = Nutrients.Zero with { Kcal = kcal, Protein = logged.Protein ?? 0 };
		return new FoodSnapshot(FoodSource.QuickAdd, null, name, MeasureUnit.Piece, perUnit);
	}

	/// <summary>
	/// Takes a shared or own food, by weight, volume or serving.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="logged">What was eaten.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The snapshot, or the failure.</returns>
	private async Task<Result<FoodSnapshot>> FoodAsync(AccountId accountId, LoggedFood logged, CancellationToken cancellationToken)
	{
		var food = await foods.FindAsync(new FoodId(logged.ReferenceId ?? Guid.Empty), cancellationToken).ConfigureAwait(false);
		var isVisible = food is not null
			&& (food.OwnerAccountId == accountId || (food.OwnerAccountId is null && food.Status == CatalogStatus.Published));
		if (!isVisible)
		{
			return Result.Failure<FoodSnapshot>(CatalogErrors.FoodNotFound, ResultExceptionType.NotFound);
		}

		var details = food!.Details; // A visible food exists.
		var unit = logged.Unit ?? details.Unit;
		if (unit != details.Unit && unit != MeasureUnit.Piece)
		{
			return Result.Failure<FoodSnapshot>(FoodEntryErrors.UnitInvalid);
		}

		var language = await catalog.LanguageAsync(accountId, cancellationToken).ConfigureAwait(false);
		var amount = unit == MeasureUnit.Piece ? details.ServingSize : 1;
		var source = food.OwnerAccountId is null ? FoodSource.Food : FoodSource.CustomFood;
		return new FoodSnapshot(source, food.Id.Value, details.Name.For(language), unit, details.Nutrients.Scale(amount / CatalogAmount));
	}

	/// <summary>
	/// Takes one serving of a shared or own recipe.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="logged">What was eaten.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The snapshot, or the failure.</returns>
	private async Task<Result<FoodSnapshot>> RecipeAsync(AccountId accountId, LoggedFood logged, CancellationToken cancellationToken)
	{
		var recipe = await recipes.FindAsync(new RecipeId(logged.ReferenceId ?? Guid.Empty), cancellationToken).ConfigureAwait(false);
		var isVisible = recipe is not null
			&& (recipe.OwnerAccountId == accountId || (recipe.OwnerAccountId is null && recipe.Status == CatalogStatus.Published));
		if (!isVisible || recipe!.Current is not { } version) // A visible recipe exists.
		{
			return Result.Failure<FoodSnapshot>(CatalogErrors.RecipeNotFound, ResultExceptionType.NotFound);
		}

		return await ServingAsync(accountId, logged, version.Content, version.Content.Lines, recipe.Id.Value, cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Takes one serving of a meal of the week in force, with its substitutions.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="logged">What was eaten; the reference is the stable meal identifier.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The snapshot, or the failure.</returns>
	private async Task<Result<FoodSnapshot>> PlannedMealAsync(AccountId accountId, LoggedFood logged, CancellationToken cancellationToken)
	{
		var gate = await featureGate.EnsureActiveAsync(accountId, VeyraFeature.Meals, cancellationToken).ConfigureAwait(false);
		if (gate.IsFailure)
		{
			return gate.ForwardFailure<FoodSnapshot>();
		}

		var stableId = logged.ReferenceId ?? Guid.Empty;
		var plan = await plans.FindActiveBySlotAsync(accountId, stableId, cancellationToken).ConfigureAwait(false);
		var meal = plan?.Slots.First(slot => slot.StableId == stableId).Meal;
		if (meal is not { State: SlotState.Planned, RecipeId: { } recipeId })
		{
			return Result.Failure<FoodSnapshot>(MealPlanErrors.SlotNotFound, ResultExceptionType.NotFound);
		}

		var recipe = await recipes.FindAsync(new RecipeId(recipeId), cancellationToken).ConfigureAwait(false);
		var content = recipe?.Versions.FirstOrDefault(version => version.Number == meal.RecipeVersion)?.Content;
		if (content is null)
		{
			return Result.Failure<FoodSnapshot>(CatalogErrors.RecipeNotFound, ResultExceptionType.NotFound);
		}

		return await ServingAsync(accountId, logged, content, meal.LinesUsed(content), stableId, cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	/// Freezes one serving of recipe lines.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <param name="logged">What was eaten.</param>
	/// <param name="content">The recipe.</param>
	/// <param name="lines">The lines used.</param>
	/// <param name="referenceId">The recipe or meal.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>The snapshot, or a unit failure.</returns>
	private async Task<Result<FoodSnapshot>> ServingAsync(
		AccountId accountId,
		LoggedFood logged,
		RecipeContent content,
		IReadOnlyList<RecipeLine> lines,
		Guid referenceId,
		CancellationToken cancellationToken)
	{
		if (logged.Unit is { } unit && unit != MeasureUnit.Piece)
		{
			return Result.Failure<FoodSnapshot>(FoodEntryErrors.UnitInvalid);
		}

		var language = await catalog.LanguageAsync(accountId, cancellationToken).ConfigureAwait(false);
		var ingredients = await catalog.AllIngredientsAsync(cancellationToken).ConfigureAwait(false);
		return new FoodSnapshot(logged.Source, referenceId, content.Name.For(language), MeasureUnit.Piece, content.PerServing(lines, ingredients));
	}
	#endregion
}
