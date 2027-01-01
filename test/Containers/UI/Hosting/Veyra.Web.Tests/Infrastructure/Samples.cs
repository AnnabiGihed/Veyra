namespace Veyra.Web.Tests.Infrastructure;

using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Builds the records that the fake API answers with.
/// </summary>
internal static class Samples
{
	#region Static Instances
	/// <summary>
	/// The identifier of the sample record.
	/// </summary>
	public static readonly Guid Id = new("0193b000-0000-7000-8000-00000000aaaa");

	/// <summary>
	/// The moment of the sample events.
	/// </summary>
	public static readonly DateTimeOffset Moment = new(2026, 12, 29, 10, 0, 0, TimeSpan.Zero);

	/// <summary>
	/// Sample nutrition values.
	/// </summary>
	public static readonly Nutrients Values = new(100, 10, 20, 5, 3, 1, 2, 0.5m);

	/// <summary>
	/// The source and licence given to sample catalog entries.
	/// </summary>
	public static readonly ContentSource Origin = new("Staff", new Uri("https://example.test/"), "Own", new DateOnly(2026, 12, 1));
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds a page.
	/// </summary>
	/// <typeparam name="T">The type of the entries.</typeparam>
	/// <param name="items">The entries.</param>
	/// <returns>The page.</returns>
	public static PageResult<T> Page<T>(params T[] items) => new(items, 1, 20, items.Length);

	/// <summary>
	/// Builds an ingredient.
	/// </summary>
	/// <returns>The ingredient.</returns>
	public static IngredientRecordView Ingredient() => new(Id, CatalogStatus.Draft, 3, new IngredientDetails(
		new LocalizedText("Carrot", null, null), Values, [], [], [], [], MeasureUnit.Gram, null, 7, Aisle.Produce, false, Origin));

	/// <summary>
	/// Builds a food.
	/// </summary>
	/// <returns>The food.</returns>
	public static FoodRecordView Food() => new(Id, CatalogStatus.Draft, 2, new FoodDetails(
		new LocalizedText("Yoghurt", null, null), "Farm", "5400000000000", Values, 125, MeasureUnit.Gram, [Allergen.Milk], Id, Origin));

	/// <summary>
	/// Builds a recipe with one published version.
	/// </summary>
	/// <returns>The recipe.</returns>
	public static RecipeRecordView Recipe() => new(Id, CatalogStatus.Published, 4, 2, 1, new RecipeContent(
		new LocalizedText("Soup", null, null), Cuisine.Belgian, 4, [MealKind.Dinner], [new RecipeLine(Id, 200, MeasureUnit.Gram, false, [])],
		[new RecipeStep(new LocalizedText("Boil", null, null), 20, false)], [Equipment.Hob], 10, 5, 20, 5, [new StorageRule(StorageKind.Refrigerated, 3)]));

	/// <summary>
	/// Builds a store.
	/// </summary>
	/// <returns>The store.</returns>
	public static StoreView Store() => new(Id, 5, new StoreDetails(
		new Guid("0193b000-0000-7000-8000-000000000001"), "Colruyt Gent", "Street 1", 51.0, 3.7,
		[new OpeningHours(DayOfWeek.Monday, new TimeOnly(9, 0), new TimeOnly(20, 0))], "Z1", true));

	/// <summary>
	/// Builds a product.
	/// </summary>
	/// <returns>The product.</returns>
	public static ProductView Product() => new(Id, 6, new ProductDetails(null, "Rice 1 kg", "5400000000000", 1, QuantityUnit.Kilogram, Id, Aisle.Pantry, "Staff"));

	/// <summary>
	/// Builds a price source.
	/// </summary>
	/// <returns>The source.</returns>
	public static SourceView Source() => new("open-prices", false, RightsStatus.Pending, null, null, null, 1);

	/// <summary>
	/// Builds an accepted observation.
	/// </summary>
	/// <returns>The observation.</returns>
	public static ObservationView Observation() => new(
		Id, "5400000000000", null, null, new Guid("0193b000-0000-7000-8000-000000000001"), "Z1", SalesChannel.Shelf, 2.49m,
		Moment, null, Moment, "staff", null, null, ObservationStatus.Accepted, null, null);

	/// <summary>
	/// Builds an import run.
	/// </summary>
	/// <param name="state">The state.</param>
	/// <returns>The run.</returns>
	public static ImportRunView Run(ImportState state) => new(
		Id, "open-prices", "be", Moment, Moment, state, 10, 8, 1, 1, state == ImportState.Failed ? "Retail.Import.Unreachable" : null, 1);

	/// <summary>
	/// Builds an audit entry.
	/// </summary>
	/// <returns>The entry.</returns>
	public static AuditEntryView Audit() => new(Id, Id, "Published", "Ingredient", Id, Moment);
	#endregion
}
