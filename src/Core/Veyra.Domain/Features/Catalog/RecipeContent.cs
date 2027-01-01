namespace Veyra.Domain.Features.Catalog;

using System.Text.Json.Serialization;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Carries one version of a recipe; allergens and nutrition are never typed but computed from the lines.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Cuisine">The cooking tradition.</param>
/// <param name="Servings">The servings the amounts make.</param>
/// <param name="MealKinds">The meals it suits.</param>
/// <param name="Lines">The ingredient amounts.</param>
/// <param name="Steps">The preparation.</param>
/// <param name="Equipment">What the kitchen needs.</param>
/// <param name="PrepMinutes">Preparation time.</param>
/// <param name="ActiveCookMinutes">Cooking time that needs attention.</param>
/// <param name="PassiveCookMinutes">Cooking time that does not.</param>
/// <param name="CleaningMinutes">Cleaning time.</param>
/// <param name="StorageRules">How long the dish keeps.</param>
public sealed record RecipeContent(
	LocalizedText Name,
	Cuisine Cuisine,
	int Servings,
	IReadOnlyList<MealKind> MealKinds,
	IReadOnlyList<RecipeLine> Lines,
	IReadOnlyList<RecipeStep> Steps,
	IReadOnlyList<Equipment> Equipment,
	int PrepMinutes,
	int ActiveCookMinutes,
	int PassiveCookMinutes,
	int CleaningMinutes,
	IReadOnlyList<StorageRule> StorageRules)
{
	#region Constants
	/// <summary>
	/// The most servings of one recipe.
	/// </summary>
	public const int MaximumServings = 24;

	/// <summary>
	/// The most ingredient lines one recipe may list.
	/// </summary>
	public const int MaximumLines = 60;

	/// <summary>
	/// The most preparation steps one recipe may list.
	/// </summary>
	public const int MaximumSteps = 40;

	/// <summary>
	/// The most substitutes of one line.
	/// </summary>
	public const int MaximumSubstitutes = 10;

	/// <summary>
	/// The largest amount of one line, which keeps nutrients and demand calculable.
	/// </summary>
	public const int MaximumQuantity = 100000;

	/// <summary>
	/// The longest time of one kind, one day.
	/// </summary>
	public const int MaximumMinutes = 1440;

	/// <summary>
	/// The longest storage, in days.
	/// </summary>
	public const int MaximumStorageDays = 365;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the minutes a cook has to attend to the dish.
	/// </summary>
	[JsonIgnore]
	public int AttendedMinutes => PrepMinutes + ActiveCookMinutes;

	/// <summary>
	/// Gets a value indicating whether the content is complete and within limits, ingredients apart.
	/// </summary>
	[JsonIgnore]
	public bool IsValid => HasValidHeader && HasValidLines && HasValidSteps && HasValidTimes;

	/// <summary>
	/// Gets a value indicating whether name, cuisine, servings, meals and equipment are usable.
	/// </summary>
	private bool HasValidHeader =>
		Name?.IsValid(LocalizedText.MaximumLength) == true
		&& Enum.IsDefined(Cuisine)
		&& Servings is > 0 and <= MaximumServings
		&& MealKinds is { Count: > 0 }
		&& MealKinds.All(Enum.IsDefined)
		&& Equipment?.All(Enum.IsDefined) == true;

	/// <summary>
	/// Gets a value indicating whether every line has a positive amount in a known unit.
	/// </summary>
	private bool HasValidLines =>
		Lines is { Count: > 0 and <= MaximumLines }
		&& Lines.All(line => line is { Quantity: > 0 and <= MaximumQuantity, SubstituteIds.Count: <= MaximumSubstitutes } && Enum.IsDefined(line.Unit));

	/// <summary>
	/// Gets a value indicating whether every step has a text and a possible duration.
	/// </summary>
	private bool HasValidSteps =>
		Steps is { Count: <= MaximumSteps }
		&& Steps.All(step => step?.Text?.IsValid(LocalizedText.MaximumLength) == true && step.Minutes is >= 0 and <= MaximumMinutes);

	/// <summary>
	/// Gets a value indicating whether times and storage rules lie within limits.
	/// </summary>
	private bool HasValidTimes =>
		new[] { PrepMinutes, ActiveCookMinutes, PassiveCookMinutes, CleaningMinutes }.All(minutes => minutes is >= 0 and <= MaximumMinutes)
		&& StorageRules?.All(rule => rule is { Days: >= 0 and <= MaximumStorageDays } && Enum.IsDefined(rule.Kind)) == true;
	#endregion

	#region Public Methods
	/// <summary>
	/// Finds how many days after cooking the dish may be eaten when kept one way.
	/// </summary>
	/// <param name="kind">Where it is kept.</param>
	/// <returns>The days, zero without a rule.</returns>
	public int StorageDays(StorageKind kind) => StorageRules.Where(rule => rule.Kind == kind).Select(rule => rule.Days).DefaultIfEmpty(0).Max();

	/// <summary>
	/// Lists every ingredient the recipe can use, substitutes included.
	/// </summary>
	/// <returns>The ingredient identifiers.</returns>
	public IEnumerable<Guid> AllIngredientIds() => Lines.SelectMany(line => line.SubstituteIds.Prepend(line.IngredientId)).Distinct();

	/// <summary>
	/// Checks that every ingredient is known and supports the unit of its line.
	/// </summary>
	/// <param name="ingredients">The known ingredients.</param>
	/// <returns><see langword="true"/> when every line and substitute can be measured.</returns>
	public bool CanBeMeasured(IReadOnlyDictionary<Guid, IngredientDetails> ingredients) =>
		Lines.All(line => line.SubstituteIds.Prepend(line.IngredientId)
			.All(id => ingredients.TryGetValue(id, out var ingredient) && ingredient.ToBaseAmount(line.Quantity, line.Unit) is not null));

	/// <summary>
	/// Calculates the energy and nutrients of one serving from ingredient amounts.
	/// </summary>
	/// <param name="lines">The lines used, after substitutions.</param>
	/// <param name="ingredients">The known ingredients; a missing one counts as nothing.</param>
	/// <returns>The values of one serving.</returns>
	public Nutrients PerServing(IEnumerable<RecipeLine> lines, IReadOnlyDictionary<Guid, IngredientDetails> ingredients) =>
		lines.Aggregate(Nutrients.Zero, (total, line) => ingredients.TryGetValue(line.IngredientId, out var ingredient)
			? total.Plus(ingredient.Nutrients.Scale((ingredient.ToBaseAmount(line.Quantity, line.Unit) ?? 0) / 100m))
			: total).Scale(1m / Servings);

	/// <summary>
	/// Collects the allergens of ingredient amounts.
	/// </summary>
	/// <param name="lines">The lines used.</param>
	/// <param name="ingredients">The known ingredients.</param>
	/// <returns>The allergens, each once and in order.</returns>
	public static IReadOnlyList<Allergen> AllergensOf(IEnumerable<RecipeLine> lines, IReadOnlyDictionary<Guid, IngredientDetails> ingredients) =>
		[.. lines.SelectMany(line => ingredients.TryGetValue(line.IngredientId, out var ingredient) ? ingredient.Allergens : []).Distinct().Order()];
	#endregion
}
