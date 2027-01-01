namespace Veyra.Infrastructure.Features.Catalog;

using System.Text.Json;
using System.Text.Json.Serialization;
using Veyra.Application.Features.Catalog.Seed;
using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the sample catalogue shipped with the application. The content is unreviewed development data.
/// </summary>
public sealed class EmbeddedCatalogSampleSource : ICatalogSampleSource
{
	#region Constants
	/// <summary>
	/// The name of the embedded file.
	/// </summary>
	private const string ResourceName = "Veyra.Infrastructure.Features.Catalog.sample-catalog.json";

	/// <summary>
	/// The day the sample values were written.
	/// </summary>
	private const string SourceDate = "2026-12-29";
	#endregion

	#region Static Instances
	/// <summary>
	/// How the file is read.
	/// </summary>
	private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

	/// <summary>
	/// The source recorded on every sample entry.
	/// </summary>
	private static readonly ContentSource Source = new(
		"Veyra sample data, not reviewed",
		null,
		"Written for development",
		DateOnly.ParseExact(SourceDate, "O", System.Globalization.CultureInfo.InvariantCulture));
	#endregion

	#region ICatalogSampleSource Implementation
	/// <inheritdoc />
	public SampleCatalog Read()
	{
		using var stream = typeof(EmbeddedCatalogSampleSource).Assembly.GetManifestResourceStream(ResourceName)
			?? throw new InvalidOperationException($"The embedded file {ResourceName} is missing.");
		var file = JsonSerializer.Deserialize<SampleFile>(stream, Options)
			?? throw new InvalidOperationException($"The embedded file {ResourceName} is empty.");
		return new SampleCatalog(
			[.. file.Ingredients.Select(ToIngredient)],
			[.. file.Recipes.Select(ToRecipe)]);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Completes an ingredient of the file.
	/// </summary>
	/// <param name="row">The row.</param>
	/// <returns>The sample ingredient.</returns>
	private static SampleIngredient ToIngredient(IngredientRow row)
	{
		var n = row.Per100;
		var details = new IngredientDetails(
			new LocalizedText(row.En, row.Fr, row.Nl),
			new Nutrients(n[0], n[1], n[2], n[3], n[4], n[5], n[6], n[7]),
			row.Allergens ?? [],
			row.Diets ?? [],
			[row.Key],
			row.Groups ?? [],
			row.Unit,
			row.GramsPerPiece,
			row.ShelfLifeDays,
			row.Aisle,
			row.IsPantryStaple,
			Source);
		return new SampleIngredient(row.Key, details);
	}

	/// <summary>
	/// Completes a recipe of the file.
	/// </summary>
	/// <param name="row">The row.</param>
	/// <returns>The sample recipe.</returns>
	private static SampleRecipe ToRecipe(RecipeRow row)
	{
		var content = new RecipeContent(
			new LocalizedText(row.En, row.Fr, row.Nl),
			row.Cuisine,
			row.Servings,
			row.Meals,
			[],
			[.. row.Steps.Select(step => new RecipeStep(new LocalizedText(step.En), step.Minutes, step.IsActive))],
			row.Equipment ?? [],
			row.Prep,
			row.Active,
			row.Passive,
			row.Cleaning,
			[.. new[] { new StorageRule(StorageKind.Refrigerated, row.FridgeDays), new StorageRule(StorageKind.Frozen, row.FreezerDays) }.Where(rule => rule.Days > 0)]);
		return new SampleRecipe(
			content,
			[.. row.Lines.Select(line => new SampleLine(line.Key, line.Quantity, line.Unit, line.IsOptional, line.Substitutes ?? []))]);
	}
	#endregion

	#region Nested Types
	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Mirrors the root of the embedded file.
	/// </summary>
	/// <param name="Ingredients">The ingredients.</param>
	/// <param name="Recipes">The recipes.</param>
	private sealed record SampleFile(IReadOnlyList<IngredientRow> Ingredients, IReadOnlyList<RecipeRow> Recipes);

	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Mirrors one ingredient of the embedded file, so that its layout can differ from the sample types.
	/// </summary>
	/// <param name="Key">The reference name.</param>
	/// <param name="En">English name.</param>
	/// <param name="Fr">French name.</param>
	/// <param name="Nl">Dutch name.</param>
	/// <param name="Per100">Energy, protein, carbohydrate, sugars, fat, saturated fat, fibre and salt per 100.</param>
	/// <param name="Aisle">The aisle.</param>
	/// <param name="Unit">Grams or millilitres.</param>
	/// <param name="GramsPerPiece">The amount of one piece.</param>
	/// <param name="ShelfLifeDays">How long it keeps.</param>
	/// <param name="IsPantryStaple">Whether kitchens usually hold it.</param>
	/// <param name="Allergens">The allergens.</param>
	/// <param name="Diets">The diets it suits.</param>
	/// <param name="Groups">The food groups guidance can ask to avoid.</param>
	private sealed record IngredientRow(
		string Key,
		string En,
		string Fr,
		string Nl,
		IReadOnlyList<decimal> Per100,
		Aisle Aisle,
		MeasureUnit Unit,
		decimal? GramsPerPiece,
		int? ShelfLifeDays,
		bool IsPantryStaple,
		IReadOnlyList<Allergen>? Allergens,
		IReadOnlyList<DietTag>? Diets,
		IReadOnlyList<FoodGroup>? Groups);

	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Mirrors one recipe of the embedded file.
	/// </summary>
	/// <param name="En">English name.</param>
	/// <param name="Fr">French name.</param>
	/// <param name="Nl">Dutch name.</param>
	/// <param name="Cuisine">The cooking tradition.</param>
	/// <param name="Servings">The servings.</param>
	/// <param name="Meals">The meals it suits.</param>
	/// <param name="Equipment">What the kitchen needs.</param>
	/// <param name="Prep">Preparation minutes.</param>
	/// <param name="Active">Attended cooking minutes.</param>
	/// <param name="Passive">Unattended cooking minutes.</param>
	/// <param name="Cleaning">Cleaning minutes.</param>
	/// <param name="FridgeDays">Days in the refrigerator.</param>
	/// <param name="FreezerDays">Days in the freezer.</param>
	/// <param name="Lines">The ingredient amounts.</param>
	/// <param name="Steps">The preparation.</param>
	private sealed record RecipeRow(
		string En,
		string Fr,
		string Nl,
		Cuisine Cuisine,
		int Servings,
		IReadOnlyList<MealKind> Meals,
		IReadOnlyList<Equipment>? Equipment,
		int Prep,
		int Active,
		int Passive,
		int Cleaning,
		int FridgeDays,
		int FreezerDays,
		IReadOnlyList<LineRow> Lines,
		IReadOnlyList<StepRow> Steps);

	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Mirrors the amount of one ingredient in a recipe of the embedded file.
	/// </summary>
	/// <param name="Key">The ingredient.</param>
	/// <param name="Quantity">The amount.</param>
	/// <param name="Unit">The unit.</param>
	/// <param name="IsOptional">Whether it can be left out.</param>
	/// <param name="Substitutes">What can take its place.</param>
	private sealed record LineRow(string Key, decimal Quantity, MeasureUnit Unit, bool IsOptional, IReadOnlyList<string>? Substitutes);

	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 12-2026
	/// Purpose     : Mirrors one preparation step of the embedded file, which has English text only.
	/// </summary>
	/// <param name="En">What to do.</param>
	/// <param name="Minutes">How long.</param>
	/// <param name="IsActive">Whether it needs attention.</param>
	private sealed record StepRow(string En, int Minutes, bool IsActive);
	#endregion
}
