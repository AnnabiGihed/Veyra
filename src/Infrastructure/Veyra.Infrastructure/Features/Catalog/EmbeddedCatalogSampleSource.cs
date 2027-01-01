namespace Veyra.Infrastructure.Features.Catalog;

using System.Text.Json;
using System.Text.Json.Serialization;
using Veyra.Application.Features.Catalog.Seed;
using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Pantry;
using Veyra.Domain.Features.Retail;
using Veyra.Infrastructure.Features.Retail;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Reads the starter content shipped with the application: general estimates nobody reviewed, and packs from
///               Open Food Facts, and shops from OpenStreetMap.
/// </summary>
public sealed class EmbeddedCatalogSampleSource : ICatalogSampleSource
{
	#region Constants
	/// <summary>
	/// The name of the embedded file.
	/// </summary>
	private const string ResourceName = "Veyra.Infrastructure.Features.Catalog.sample-catalog.json";

	/// <summary>
	/// The name of the embedded file with packs, kept apart because its data comes from Open Food Facts under the ODbL.
	/// </summary>
	private const string ProductsName = "Veyra.Infrastructure.Features.Catalog.sample-products.json";

	/// <summary>
	/// The name of the embedded file with shops, kept apart because its data comes from OpenStreetMap under the ODbL.
	/// </summary>
	private const string StoresName = "Veyra.Infrastructure.Features.Catalog.sample-stores.json";

	/// <summary>
	/// What a pack names as its source, which the licence of the data asks for.
	/// </summary>
	private const string ProductSource = "Open Food Facts";

	/// <summary>
	/// Where the decision to use the open sources is written down.
	/// </summary>
	private const string GrantEvidence = "ADR-0022: the owner accepted the Open Database License (ODbL) 1.0 on 2027-01-01.";

	/// <summary>
	/// The licence of the open sources.
	/// </summary>
	private const string LicenseAddress = "https://opendatacommons.org/licenses/odbl/1-0/";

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
		"Veyra starter data, not reviewed",
		null,
		"Written for Veyra",
		DateOnly.ParseExact(SourceDate, "O", System.Globalization.CultureInfo.InvariantCulture));
	#endregion

	#region ICatalogSampleSource Implementation
	/// <inheritdoc />
	public SampleCatalog Read()
	{
		var file = ReadFile<SampleFile>(ResourceName);
		return new SampleCatalog(
			[.. file.Ingredients.Select(ToIngredient)],
			[.. file.Recipes.Select(ToRecipe)],
			[.. file.Ingredients.Select(ToFood), .. file.Foods.Select(ToFood)],
			[.. ReadFile<ProductsFile>(ProductsName).Products.Select(ToProduct)],
			[new SampleGrant(OpenPricesSource.SourceName, new GrantDetails(RightsStatus.Approved, GrantEvidence, new Uri(LicenseAddress), null))]);
	}

	/// <inheritdoc />
	public IReadOnlyList<SampleStore> ReadStores() => [.. ReadFile<StoresFile>(StoresName).Stores.Select(ToStore)];
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads an embedded file.
	/// </summary>
	/// <typeparam name="TFile">What it holds.</typeparam>
	/// <param name="name">The name of the resource.</param>
	/// <returns>The content.</returns>
	/// <exception cref="InvalidOperationException">The build left the file out, or it is empty.</exception>
	private static TFile ReadFile<TFile>(string name)
	{
		using var stream = typeof(EmbeddedCatalogSampleSource).Assembly.GetManifestResourceStream(name)
			?? throw new InvalidOperationException($"The embedded file {name} is missing.");
		return JsonSerializer.Deserialize<TFile>(stream, Options)
			?? throw new InvalidOperationException($"The embedded file {name} is empty.");
	}

	/// <summary>
	/// Maps eight values per 100 grams or millilitres, in the order of <see cref="Nutrients"/>.
	/// </summary>
	/// <param name="values">The values.</param>
	/// <returns>The nutrients.</returns>
	private static Nutrients ToNutrients(IReadOnlyList<decimal> values) =>
		new(values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7]);

	/// <summary>
	/// Offers an ingredient as a food that can be logged.
	/// </summary>
	/// <param name="row">The row of the ingredient.</param>
	/// <returns>The food.</returns>
	private static SampleFood ToFood(IngredientRow row) =>
		new(row.Key, row.Key, new FoodDetails(new LocalizedText(row.En, row.Fr, row.Nl), null, null, ToNutrients(row.Per100), row.Serving, row.Unit, row.Allergens ?? [], null, Source));

	/// <summary>
	/// Maps a prepared food.
	/// </summary>
	/// <param name="row">The row.</param>
	/// <returns>The food.</returns>
	private static SampleFood ToFood(FoodRow row) =>
		new(row.Key, null, new FoodDetails(new LocalizedText(row.En, row.Fr, row.Nl), null, null, ToNutrients(row.Per100), row.Serving, row.Unit, row.Allergens ?? [], null, Source));

	/// <summary>
	/// Maps a pack.
	/// </summary>
	/// <param name="row">The row.</param>
	/// <returns>The pack.</returns>
	private static SampleProduct ToProduct(ProductRow row) =>
		new(row.Ingredient, new ProductDetails(ChainOf(row.Chain), row.Name, row.Barcode, row.Quantity, row.Unit, null, row.Aisle, ProductSource));

	/// <summary>
	/// Maps a shop. Nobody of Veyra checked it.
	/// </summary>
	/// <param name="row">The row.</param>
	/// <returns>The shop.</returns>
	private static SampleStore ToStore(StoreRow row) =>
		new(Store.MapKeyPrefix + row.Key, new StoreDetails(ChainNamed(row.Chain), row.Name, row.Address, row.Latitude, row.Longitude, row.Hours, null, false));

	/// <summary>
	/// Finds the chain that sells a house brand.
	/// </summary>
	/// <param name="name">The name of the chain, or <see langword="null"/> for a brand several shops sell.</param>
	/// <returns>The chain, or <see langword="null"/>.</returns>
	private static Guid? ChainOf(string? name) => name is null ? null : ChainNamed(name);

	/// <summary>
	/// Finds a supported chain.
	/// </summary>
	/// <param name="name">Its name.</param>
	/// <returns>The chain.</returns>
	/// <exception cref="InvalidOperationException">The file names an unknown chain.</exception>
	private static Guid ChainNamed(string name) =>
		Chain.Supported.FirstOrDefault(chain => string.Equals(chain.Name, name, StringComparison.Ordinal))?.Id.Value
			?? throw new InvalidOperationException($"The chain {name} is unknown.");

	/// <summary>
	/// Completes an ingredient of the file.
	/// </summary>
	/// <param name="row">The row.</param>
	/// <returns>The sample ingredient.</returns>
	private static SampleIngredient ToIngredient(IngredientRow row)
	{
		var details = new IngredientDetails(
			new LocalizedText(row.En, row.Fr, row.Nl),
			ToNutrients(row.Per100),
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
			[.. row.Steps.Select(step => new RecipeStep(new LocalizedText(step.En, step.Fr, step.Nl), step.Minutes, step.IsActive))],
			row.Equipment ?? [],
			row.Prep,
			row.Active,
			row.Passive,
			row.Cleaning,
			[.. new[] { new StorageRule(StorageKind.Refrigerated, row.FridgeDays), new StorageRule(StorageKind.Frozen, row.FreezerDays) }.Where(rule => rule.Days > 0)]);
		return new SampleRecipe(
			row.Key,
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
	/// <param name="Foods">The prepared foods.</param>
	private sealed record SampleFile(IReadOnlyList<IngredientRow> Ingredients, IReadOnlyList<RecipeRow> Recipes, IReadOnlyList<FoodRow> Foods);

	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 01-2027
	/// Purpose     : Mirrors one prepared food of the embedded file.
	/// </summary>
	/// <param name="Key">The reference name.</param>
	/// <param name="En">English name.</param>
	/// <param name="Fr">French name.</param>
	/// <param name="Nl">Dutch name.</param>
	/// <param name="Per100">The values per 100, in the order of an ingredient.</param>
	/// <param name="Unit">Grams or millilitres.</param>
	/// <param name="Serving">The usual amount.</param>
	/// <param name="Allergens">The allergens.</param>
	private sealed record FoodRow(
		string Key,
		string En,
		string Fr,
		string Nl,
		IReadOnlyList<decimal> Per100,
		MeasureUnit Unit,
		decimal Serving,
		IReadOnlyList<Allergen>? Allergens);

	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 01-2027
	/// Purpose     : Mirrors the root of the embedded file with packs.
	/// </summary>
	/// <param name="Products">The packs.</param>
	private sealed record ProductsFile(IReadOnlyList<ProductRow> Products);

	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 01-2027
	/// Purpose     : Mirrors one pack of the embedded file.
	/// </summary>
	/// <param name="Ingredient">The ingredient it holds.</param>
	/// <param name="Barcode">The digits under the code.</param>
	/// <param name="Name">The name on the pack.</param>
	/// <param name="Quantity">The content.</param>
	/// <param name="Unit">The unit of the content.</param>
	/// <param name="Aisle">Where it lies in the shop.</param>
	/// <param name="Chain">The chain of a house brand.</param>
	private sealed record ProductRow(string Ingredient, string Barcode, string Name, decimal Quantity, QuantityUnit Unit, Aisle Aisle, string? Chain);

	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 01-2027
	/// Purpose     : Mirrors the root of the embedded file with shops.
	/// </summary>
	/// <param name="Stores">The shops.</param>
	private sealed record StoresFile(IReadOnlyList<StoreRow> Stores);

	/// <summary>
	/// Author      : Gihed Annabi
	/// Date        : 01-2027
	/// Purpose     : Mirrors one shop of the embedded file.
	/// </summary>
	/// <param name="Key">The kind and number of its element on OpenStreetMap, such as <c>way/123</c>.</param>
	/// <param name="Chain">The name of its chain.</param>
	/// <param name="Name">The name of the shop.</param>
	/// <param name="Address">The address.</param>
	/// <param name="Latitude">The latitude in degrees.</param>
	/// <param name="Longitude">The longitude in degrees.</param>
	/// <param name="Hours">The opening hours; empty when the map has none that fit one interval a day.</param>
	private sealed record StoreRow(string Key, string Chain, string Name, string Address, double Latitude, double Longitude, IReadOnlyList<OpeningHours> Hours);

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
	/// <param name="Serving">The usual amount when it is logged on its own.</param>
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
		decimal Serving,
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
	/// <param name="Key">The reference name.</param>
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
		string Key,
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
	/// Purpose     : Mirrors one preparation step of the embedded file.
	/// </summary>
	/// <param name="En">What to do, in English.</param>
	/// <param name="Fr">What to do, in French.</param>
	/// <param name="Nl">What to do, in Dutch.</param>
	/// <param name="Minutes">How long.</param>
	/// <param name="IsActive">Whether it needs attention.</param>
	private sealed record StepRow(string En, string Fr, string Nl, int Minutes, bool IsActive);
	#endregion
}
