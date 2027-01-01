namespace Veyra.Domain.Features.Meals;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries the state of one planning run: what is planned, how often a recipe is used and which dishes are left
///               over.
/// </summary>
internal sealed class PlanningWeek
{
	#region Constants
	/// <summary>
	/// The days of a week.
	/// </summary>
	private const int DaysPerWeek = 7;

	/// <summary>
	/// The offset of Saturday from Monday.
	/// </summary>
	private const int FirstWeekendOffset = 5;
	#endregion

	#region Fields
	/// <summary>
	/// The planning input.
	/// </summary>
	private readonly PlannerInput input;
	/// <summary>
	/// Orders the safe recipes.
	/// </summary>
	private readonly RecipeScore score;
	/// <summary>
	/// The meals planned so far, in date order.
	/// </summary>
	private readonly List<PlannedMeal> meals = [];
	/// <summary>
	/// The dish that the next meal of a kind may finish.
	/// </summary>
	private readonly Dictionary<MealKind, PlannedMeal> leftovers = [];
	/// <summary>
	/// How often each recipe is in the week.
	/// </summary>
	private readonly Dictionary<Guid, int> uses = [];
	/// <summary>
	/// The resolved lines of offered recipes.
	/// </summary>
	private readonly Dictionary<Guid, ResolvedRecipe> resolutions = [];
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="PlanningWeek"/> class.
	/// </summary>
	/// <param name="input">Everything the plan depends on.</param>
	internal PlanningWeek(PlannerInput input)
	{
		this.input = input;
		score = new RecipeScore(input);
		foreach (var kept in input.Kept.Where(meal => meal.State == SlotState.Planned && meal.RecipeId is not null))
		{
			Count(kept.RecipeId!.Value); // The filter above keeps only meals with a recipe.
		}
	}
	#endregion

	#region Internal Methods
	/// <summary>
	/// Plans one meal.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <param name="kind">The meal.</param>
	internal void Fill(DateOnly date, MealKind kind)
	{
		var kept = input.Kept.FirstOrDefault(meal => meal.Date == date && meal.Kind == kind);

		// The past is a record of what was planned then, so it never changes.
		if (date < input.FirstOpenDate)
		{
			if (kept is not null)
			{
				Add(kept);
			}

			return;
		}

		if (kept is not null && TryKeep(kept) is { } unchanged)
		{
			Add(unchanged);
			return;
		}

		if (kept is null && input.Preferences.EatingOut.Contains(new EatingOutSlot(date.DayOfWeek, kind)))
		{
			Add(PlannedMeal.Without(date, kind, SlotState.EatingOut));
			return;
		}

		var chosen = TakeLeftover(date, kind) ?? CookFresh(date, kind);
		Add(kept is { IsLocked: true, State: SlotState.Planned } ? chosen with { Reasons = [.. chosen.Reasons, SlotReason.LockReleased] } : chosen);
	}

	/// <summary>
	/// Ranks the recipes that may be planned at a meal.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <param name="kind">The meal.</param>
	/// <returns>The candidates, or the rule that left none.</returns>
	internal CandidateMeals Candidates(DateOnly date, MealKind kind)
	{
		var suited = input.Recipes.Where(recipe => recipe.IsOffered && recipe.Content.MealKinds.Contains(kind)).ToList();
		if (suited.Count == 0)
		{
			return new CandidateMeals([], MealConstraint.NoRecipe);
		}

		var equipped = suited.Where(recipe => recipe.Content.Equipment.All(input.Preferences.Equipment.Contains)).ToList();
		if (equipped.Count == 0)
		{
			return new CandidateMeals([], MealConstraint.Equipment);
		}

		var timely = equipped.Where(recipe => FitsTime(recipe.Content, date)).ToList();
		if (timely.Count == 0)
		{
			return new CandidateMeals([], MealConstraint.Time);
		}

		return Rank(timely, date, kind);
	}

	/// <summary>
	/// Finishes the run by counting the portions each cooking has to make.
	/// </summary>
	/// <returns>The meals.</returns>
	internal IReadOnlyList<PlannedMeal> Meals() => [.. meals.Select(WithCookedServings)];
	#endregion

	#region Private Helpers
	/// <summary>
	/// Applies safety and repetition and orders what is left.
	/// </summary>
	/// <param name="timely">The recipes that fit meal, equipment and time.</param>
	/// <param name="date">The day.</param>
	/// <param name="kind">The meal.</param>
	/// <returns>The candidates, or the rule that left none.</returns>
	private CandidateMeals Rank(List<PlannerRecipe> timely, DateOnly date, MealKind kind)
	{
		var safe = timely.Where(recipe => Resolve(recipe).BlockedBy is null).ToList();
		if (safe.Count == 0)
		{
			return new CandidateMeals([], timely.Min(recipe => Resolve(recipe).BlockedBy));
		}

		var allowed = safe.Where(recipe => uses.GetValueOrDefault(recipe.Id) < input.Preferences.RepetitionLimit).ToList();
		if (allowed.Count == 0)
		{
			return new CandidateMeals([], MealConstraint.Repetition);
		}

		var ranked = allowed
			.OrderBy(recipe => score.Of(recipe, Resolve(recipe), date, kind, uses.GetValueOrDefault(recipe.Id), meals))
			.ThenBy(recipe => recipe.Id)
			.Select(recipe => Compose(recipe, date, kind));
		return new CandidateMeals([.. ranked], null);
	}

	/// <summary>
	/// Chooses the best candidate and remembers it for leftovers.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <param name="kind">The meal.</param>
	/// <returns>The meal, or an infeasible one.</returns>
	private PlannedMeal CookFresh(DateOnly date, MealKind kind)
	{
		var candidates = Candidates(date, kind);
		if (candidates.Meals.Count == 0)
		{
			return PlannedMeal.Without(date, kind, SlotState.Infeasible, candidates.BlockedBy);
		}

		var chosen = candidates.Meals[0];
		Count(chosen.RecipeId!.Value); // A candidate always has a recipe.
		RememberLeftover(chosen);
		return chosen;
	}

	/// <summary>
	/// Builds the meal of a recipe, cooked ahead when it keeps.
	/// </summary>
	/// <param name="recipe">The recipe.</param>
	/// <param name="date">The day.</param>
	/// <param name="kind">The meal.</param>
	/// <returns>A fresh planned meal.</returns>
	private PlannedMeal Compose(PlannerRecipe recipe, DateOnly date, MealKind kind)
	{
		var resolved = Resolve(recipe);
		var batchDate = BatchDate();
		var isBatched = IsBatchable(recipe.Content, date);
		var cookedOn = isBatched ? batchDate : date;
		List<SlotReason> reasons = [];
		if (isBatched)
		{
			reasons.Add(SlotReason.BatchCooked);
		}

		if (date.DayNumber - cookedOn.DayNumber > recipe.Content.StorageDays(StorageKind.Refrigerated))
		{
			reasons.Add(SlotReason.FromFreezer);
		}

		reasons.AddRange(score.Reasons(recipe, resolved, meals));
		var servings = input.Preferences.Servings;
		return new PlannedMeal(date, kind, SlotState.Planned, recipe.Id, recipe.Version, servings, servings, false, null, cookedOn, reasons, resolved.Substitutions, resolved.OmittedIngredientIds, null);
	}

	/// <summary>
	/// Keeps a meal as long as it is still safe, available and, for a leftover, still cooked.
	/// </summary>
	/// <param name="kept">The meal to keep.</param>
	/// <returns>The meal to keep, or null to plan it again.</returns>
	private PlannedMeal? TryKeep(PlannedMeal kept)
	{
		if (kept.State is SlotState.EatingOut or SlotState.Skipped)
		{
			return kept;
		}

		var recipe = input.Recipes.FirstOrDefault(candidate => candidate.Id == kept.RecipeId && candidate.Version == kept.RecipeVersion);
		if (kept.State != SlotState.Planned || recipe is null || recipe.IsWithdrawn || Resolve(recipe).BlockedBy is not null || !HasSource(kept))
		{
			if (kept.State == SlotState.Planned && kept.RecipeId is { } released)
			{
				uses[released]--;
			}

			return null;
		}

		var resolved = Resolve(recipe);
		return kept with { Substitutions = resolved.Substitutions, OmittedIngredientIds = resolved.OmittedIngredientIds };
	}

	/// <summary>
	/// Checks that a leftover still has its cooked dish.
	/// </summary>
	/// <param name="kept">The meal to keep.</param>
	/// <returns><see langword="true"/> when it is no leftover or the dish is still planned.</returns>
	private bool HasSource(PlannedMeal kept) =>
		kept.LeftoverOf is not { } source
		|| meals.Exists(meal => meal.Date == source && meal.Kind == kept.Kind && meal.RecipeId == kept.RecipeId && meal.LeftoverOf is null);

	/// <summary>
	/// Uses the remembered dish while storage and repetition allow it.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <param name="kind">The meal.</param>
	/// <returns>The leftover meal, or null.</returns>
	private PlannedMeal? TakeLeftover(DateOnly date, MealKind kind)
	{
		if (!leftovers.Remove(kind, out var source))
		{
			return null;
		}

		var recipeId = source.RecipeId!.Value; // Only planned dishes are remembered.
		var recipe = input.Recipes.First(candidate => candidate.Id == recipeId && candidate.Version == source.RecipeVersion);
		var age = date.DayNumber - source.CookedOn!.Value.DayNumber; // A planned dish has a cooking day.
		if (age > recipe.Content.StorageDays(StorageKind.Refrigerated) || uses.GetValueOrDefault(recipeId) >= input.Preferences.RepetitionLimit)
		{
			return null;
		}

		Count(recipeId);
		return source with { Date = date, CookedServings = 0, LeftoverOf = source.Date, Reasons = [SlotReason.Leftover] };
	}

	/// <summary>
	/// Offers a freshly cooked lunch or dinner to the next meal of its kind when batch cooking is on.
	/// </summary>
	/// <param name="meal">The meal.</param>
	private void RememberLeftover(PlannedMeal meal)
	{
		if (input.Preferences.BatchCooking && meal.Kind is MealKind.Lunch or MealKind.Dinner)
		{
			leftovers[meal.Kind] = meal;
		}
	}

	/// <summary>
	/// Checks the time at the stove on that day; a dish cooked in the batch session needs none then.
	/// </summary>
	/// <param name="content">The recipe content.</param>
	/// <param name="date">The day.</param>
	/// <returns><see langword="true"/> when the recipe fits.</returns>
	private bool FitsTime(RecipeContent content, DateOnly date)
	{
		var limit = date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday
			? input.Preferences.MaxPrepMinutesWeekend
			: input.Preferences.MaxPrepMinutesWeekday;
		return IsBatchable(content, date) || content.AttendedMinutes <= limit;
	}

	/// <summary>
	/// Finds the day of the batch session.
	/// </summary>
	/// <returns>The date.</returns>
	private DateOnly BatchDate()
	{
		var offset = ((int)input.Preferences.BatchWeekday + DaysPerWeek - 1) % DaysPerWeek;

		// A weekend session prepares the coming week, so it falls on the weekend before the planned Monday.
		return input.Monday.AddDays(offset >= FirstWeekendOffset ? offset - DaysPerWeek : offset);
	}

	/// <summary>
	/// A dish is cooked ahead when batch cooking is on and it keeps until the meal, chilled or frozen.
	/// </summary>
	/// <param name="content">The recipe.</param>
	/// <param name="date">The day of the meal.</param>
	/// <returns><see langword="true"/> when the dish can be cooked in the batch session.</returns>
	private bool IsBatchable(RecipeContent content, DateOnly date)
	{
		var age = date.DayNumber - BatchDate().DayNumber;
		var keeps = Math.Max(content.StorageDays(StorageKind.Refrigerated), content.StorageDays(StorageKind.Frozen));
		return input.Preferences.BatchCooking && keeps > 0 && age >= 0 && age <= keeps;
	}

	/// <summary>
	/// Adds the portions of the leftovers to the meal that cooks them.
	/// </summary>
	/// <param name="meal">The meal.</param>
	/// <returns>The meal with its cooked portions.</returns>
	private PlannedMeal WithCookedServings(PlannedMeal meal)
	{
		if (meal.Date < input.FirstOpenDate || meal.State != SlotState.Planned || meal.LeftoverOf is not null)
		{
			return meal;
		}

		var reused = meals.Count(other => other.LeftoverOf == meal.Date && other.Kind == meal.Kind);
		return meal with { CookedServings = meal.Servings * (1 + reused) };
	}

	/// <summary>
	/// Applies the rules to a recipe.
	/// </summary>
	/// <param name="recipe">The recipe.</param>
	/// <returns>The resolution.</returns>
	private ResolvedRecipe Resolve(PlannerRecipe recipe)
	{
		// Older versions of a recipe resolve on their own, so only offered ones are cached.
		if (!recipe.IsOffered)
		{
			return ResolvedRecipe.From(recipe.Content, input.Rules, input.Ingredients);
		}

		if (!resolutions.TryGetValue(recipe.Id, out var resolved))
		{
			resolved = ResolvedRecipe.From(recipe.Content, input.Rules, input.Ingredients);
			resolutions[recipe.Id] = resolved;
		}

		return resolved;
	}

	/// <summary>
	/// Counts one appearance of a recipe.
	/// </summary>
	/// <param name="recipeId">The recipe.</param>
	private void Count(Guid recipeId) => uses[recipeId] = uses.GetValueOrDefault(recipeId) + 1;

	/// <summary>
	/// Adds a planned meal.
	/// </summary>
	/// <param name="meal">The meal.</param>
	private void Add(PlannedMeal meal) => meals.Add(meal);
	#endregion
}
