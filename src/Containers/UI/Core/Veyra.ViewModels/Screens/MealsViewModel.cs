namespace Veyra.ViewModels.Screens;

using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Drives the weekly meal screen: propose, confirm, swap, lock and read recipes.
/// </summary>
/// <param name="services">The shared services.</param>
public sealed class MealsViewModel(ScreenServices services) : ScreenViewModel(services)
{
	#region Fields
	/// <summary>
	/// The names of ingredients seen on this screen.
	/// </summary>
	private readonly Dictionary<Guid, string> names = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the Monday of the week shown.
	/// </summary>
	public DateOnly Monday { get; private set; }

	/// <summary>
	/// Gets the plan or proposal of the week, or null.
	/// </summary>
	public MealPlanView? Plan { get; private set; }

	/// <summary>
	/// Gets the ingredients marked as not to be had.
	/// </summary>
	public IReadOnlyList<Guid> UnavailableIds { get; private set; } = [];

	/// <summary>
	/// Gets the slot whose alternatives are shown.
	/// </summary>
	public MealSlotView? Swapping { get; private set; }

	/// <summary>
	/// Gets the meals that may replace <see cref="Swapping"/>.
	/// </summary>
	public IReadOnlyList<MealSlotView> Alternatives { get; private set; } = [];

	/// <summary>
	/// Gets the recipe shown, or null.
	/// </summary>
	public RecipeView? Recipe { get; private set; }
	#endregion

	#region Public Methods
	/// <summary>
	/// Asks for a proposal for the week.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is shown.</returns>
	public Task ProposeAsync(CancellationToken cancellationToken) =>
		ShowAsync(Endpoints.ProposeMealPlan(Monday, new ProposeMealPlanRequest(null)), cancellationToken);

	/// <summary>
	/// Confirms the proposal shown.
	/// </summary>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the plan is shown.</returns>
	public Task ConfirmAsync(CancellationToken cancellationToken) =>
		Plan is null ? Task.CompletedTask : ShowAsync(Endpoints.ConfirmMealPlan(Plan.Id, new ConfirmMealPlanRequest(Plan.Version)), cancellationToken);

	/// <summary>
	/// Locks or unlocks a meal.
	/// </summary>
	/// <param name="slot">The meal.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the plan is shown.</returns>
	public Task ToggleLockAsync(MealSlotView slot, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(slot);
		if (Plan is null)
		{
			return Task.CompletedTask;
		}

		var request = slot.IsLocked
			? Endpoints.UnlockMeal(Monday, slot.StableId, Plan.Revision)
			: Endpoints.LockMeal(Monday, slot.StableId, new MealRevisionRequest(Plan.Revision));
		return ShowAsync(request, cancellationToken);
	}

	/// <summary>
	/// Lists the meals that may replace one.
	/// </summary>
	/// <param name="slot">The meal.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when they are shown.</returns>
	public async Task ShowAlternativesAsync(MealSlotView slot, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(slot);
		var result = await ChangeAsync(Endpoints.MealAlternatives(Monday, slot.StableId), cancellationToken).ConfigureAwait(false);
		Swapping = result.Value is null ? null : slot;
		Alternatives = result.Value ?? [];
		Notify();
	}

	/// <summary>
	/// Swaps the chosen meal for another recipe.
	/// </summary>
	/// <param name="recipeId">The alternative chosen for the slot being swapped.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the plan is shown.</returns>
	public async Task SwapAsync(Guid recipeId, CancellationToken cancellationToken)
	{
		if (Plan is null || Swapping is null)
		{
			return;
		}

		await ShowAsync(Endpoints.SwapMeal(Monday, Swapping.StableId, new SwapMealRequest(recipeId, Plan.Revision)), cancellationToken).ConfigureAwait(false);
		Swapping = null;
		Notify();
	}

	/// <summary>
	/// Says whether a meal is cooked at home, eaten out or skipped.
	/// </summary>
	/// <param name="slot">The meal.</param>
	/// <param name="attendance">What happens with it.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the plan is shown.</returns>
	public Task SetAttendanceAsync(MealSlotView slot, MealAttendance attendance, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(slot);
		return Plan is null
			? Task.CompletedTask
			: ShowAsync(Endpoints.MealAttendance(Monday, slot.StableId, new MealAttendanceRequest(attendance, Plan.Revision)), cancellationToken);
	}

	/// <summary>
	/// Marks an ingredient as not to be had, so that the server revises the meals that use it.
	/// </summary>
	/// <param name="ingredient">The ingredient of the open recipe.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the revised plan is shown.</returns>
	public Task MarkUnavailableAsync(IngredientNameView ingredient, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(ingredient);
		names[ingredient.Id] = ingredient.Name;
		return SendUnavailableAsync(UnavailableIds.Append(ingredient.Id).Distinct().ToList(), cancellationToken);
	}

	/// <summary>
	/// Marks an ingredient as available again.
	/// </summary>
	/// <param name="id">The ingredient.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the revised plan is shown.</returns>
	public Task RestoreIngredientAsync(Guid id, CancellationToken cancellationToken) =>
		SendUnavailableAsync(UnavailableIds.Where(other => other != id).ToList(), cancellationToken);

	/// <summary>
	/// Gives the name of an ingredient when the screen has seen it.
	/// </summary>
	/// <param name="id">The ingredient.</param>
	/// <returns>The name, or null.</returns>
	public string? IngredientName(Guid id) => names.TryGetValue(id, out var name) ? name : null;

	/// <summary>
	/// Opens a recipe, from the cache when offline.
	/// </summary>
	/// <param name="recipeId">The recipe to show.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when it is shown.</returns>
	public async Task OpenRecipeAsync(Guid recipeId, CancellationToken cancellationToken)
	{
		Recipe = await ReadAsync(Endpoints.Recipe(recipeId), cancellationToken).ConfigureAwait(false);
		Notify();
	}

	/// <summary>
	/// Closes the recipe or the alternatives.
	/// </summary>
	public void Close()
	{
		Recipe = null;
		Swapping = null;
		Notify();
	}
	#endregion

	#region Protected Methods
	/// <inheritdoc />
	protected override bool HasContent => Plan is not null;

	/// <inheritdoc />
	protected override async Task LoadCoreAsync(CancellationToken cancellationToken)
	{
		var today = await TodayAsync(cancellationToken).ConfigureAwait(false);
		Monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
		Plan = await ReadAsync(Endpoints.MealPlan(Monday), cancellationToken).ConfigureAwait(false);
		if (State is ScreenState.FeatureOff or ScreenState.Failed)
		{
			return;
		}

		var preferences = await ReadAsync(Endpoints.MealPreferences(), cancellationToken).ConfigureAwait(false);
		UnavailableIds = preferences?.UnavailableIngredientIds ?? [];
		foreach (var ids in UnavailableIds.Where(id => !names.ContainsKey(id)).Chunk(Endpoints.MaximumIngredientIds))
		{
			foreach (var ingredient in await ReadAsync(Endpoints.IngredientsById(ids), cancellationToken).ConfigureAwait(false) ?? [])
			{
				names[ingredient.Id] = ingredient.Name;
			}
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Sends the whole list of unavailable ingredients and takes the revised plan of this week.
	/// </summary>
	/// <param name="ids">The ingredients.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the plan is shown.</returns>
	private async Task SendUnavailableAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken)
	{
		var request = Endpoints.UnavailableIngredients(new UnavailableIngredientsRequest(ids));
		var result = await ChangeAsync(request, cancellationToken).ConfigureAwait(false);
		if (result.Value is { } revised)
		{
			UnavailableIds = revised.Preferences.UnavailableIngredientIds;
			Plan = revised.RevisedPlans.FirstOrDefault(plan => plan.Monday == Monday) ?? Plan;
			Recipe = null;
			Say("Meals.Revised", isProblem: false);
		}
	}

	/// <summary>
	/// Sends a change of the meal plan and shows the plan that comes back.
	/// </summary>
	/// <param name="request">The call that returns the plan.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>A task that completes when the returned plan is on screen.</returns>
	private async Task ShowAsync(ApiRequest<MealPlanView> request, CancellationToken cancellationToken)
	{
		var result = await ChangeAsync(request, cancellationToken).ConfigureAwait(false);
		if (result.Value is not null)
		{
			Plan = result.Value;
			ShowContent();
		}
	}
	#endregion
}
