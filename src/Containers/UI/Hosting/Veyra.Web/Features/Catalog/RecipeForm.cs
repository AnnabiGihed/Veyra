namespace Veyra.Web.Features.Catalog;

using Veyra.Web.Features.Shared.Api.Contracts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds a recipe while staff create or change it.
/// </summary>
public sealed class RecipeForm
{
	#region Constants
	/// <summary>
	/// The servings that a new recipe starts with.
	/// </summary>
	private const int DefaultServings = 2;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the identifier of the changed record, or nothing for a new one.
	/// </summary>
	public Guid? Id { get; private init; }

	/// <summary>
	/// Gets the version the change builds on, or nothing for a new record.
	/// </summary>
	public int? Version { get; private init; }

	/// <summary>
	/// Gets the number of the content shown.
	/// </summary>
	public int Number { get; private init; }

	/// <summary>
	/// Gets the number of the published content, or 0.
	/// </summary>
	public int PublishedNumber { get; private init; }

	/// <summary>
	/// Gets the name.
	/// </summary>
	public LocalizedTextForm Name { get; private init; } = new();

	/// <summary>
	/// Gets or sets the cuisine.
	/// </summary>
	public Cuisine Cuisine { get; set; }

	/// <summary>
	/// Gets or sets the servings it makes.
	/// </summary>
	public int Servings { get; set; } = DefaultServings;

	/// <summary>
	/// Gets or sets the meals it fits.
	/// </summary>
	public IEnumerable<MealKind> MealKinds { get; set; } = [];

	/// <summary>
	/// Gets the ingredient lines.
	/// </summary>
	public IList<RecipeLineForm> Lines { get; private init; } = [];

	/// <summary>
	/// Gets the steps.
	/// </summary>
	public IList<RecipeStepForm> Steps { get; private init; } = [];

	/// <summary>
	/// Gets the storage rules.
	/// </summary>
	public IList<StorageRuleForm> StorageRules { get; private init; } = [];

	/// <summary>
	/// Gets or sets the equipment.
	/// </summary>
	public IEnumerable<Equipment> Equipment { get; set; } = [];

	/// <summary>
	/// Gets or sets the preparation time.
	/// </summary>
	public int PrepMinutes { get; set; }

	/// <summary>
	/// Gets or sets the cooking time that needs the cook.
	/// </summary>
	public int ActiveCookMinutes { get; set; }

	/// <summary>
	/// Gets or sets the cooking time that runs alone.
	/// </summary>
	public int PassiveCookMinutes { get; set; }

	/// <summary>
	/// Gets or sets the cleaning time.
	/// </summary>
	public int CleaningMinutes { get; set; }
	#endregion

	#region Factory Methods
	/// <summary>
	/// Fills the form from a stored recipe.
	/// </summary>
	/// <param name="record">The stored recipe.</param>
	/// <returns>The form of a change.</returns>
	public static RecipeForm From(RecipeRecordView record)
	{
		ArgumentNullException.ThrowIfNull(record);
		var content = record.Content;
		return new RecipeForm
		{
			Id = record.Id,
			Version = record.Version,
			Number = record.Number,
			PublishedNumber = record.PublishedNumber,
			Name = LocalizedTextForm.From(content.Name),
			Cuisine = content.Cuisine,
			Servings = content.Servings,
			MealKinds = content.MealKinds,
			Equipment = content.Equipment,
			PrepMinutes = content.PrepMinutes,
			ActiveCookMinutes = content.ActiveCookMinutes,
			PassiveCookMinutes = content.PassiveCookMinutes,
			CleaningMinutes = content.CleaningMinutes,
			Lines = [.. content.Lines.Select(From)],
			Steps = [.. content.Steps.Select(From)],
			StorageRules = [.. content.StorageRules.Select(rule => new StorageRuleForm { Kind = rule.Kind, Days = rule.Days })],
		};
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Builds the request that saves the recipe. A line without an ingredient is left out.
	/// </summary>
	/// <returns>The request.</returns>
	public SaveRecipeRequest ToRequest() => new(
		new RecipeContent(
			Name.ToText(),
			Cuisine,
			Servings,
			[.. MealKinds ?? []],
			[.. Lines.Where(line => line.IngredientId is not null).Select(ToLine)],
			[.. Steps.Select(step => new RecipeStep(step.Text.ToText(), step.Minutes, step.IsActive))],
			[.. Equipment ?? []],
			PrepMinutes,
			ActiveCookMinutes,
			PassiveCookMinutes,
			CleaningMinutes,
			[.. StorageRules.Select(rule => new StorageRule(rule.Kind, rule.Days))]),
		Version);
	#endregion

	#region Private Helpers
	/// <summary>
	/// Fills the form of one line.
	/// </summary>
	/// <param name="line">The stored line.</param>
	/// <returns>The form.</returns>
	private static RecipeLineForm From(RecipeLine line) => new()
	{
		IngredientId = line.IngredientId,
		Quantity = line.Quantity,
		Unit = line.Unit,
		IsOptional = line.IsOptional,
		SubstituteIds = line.SubstituteIds,
	};

	/// <summary>
	/// Fills the form of one step.
	/// </summary>
	/// <param name="step">The stored step.</param>
	/// <returns>The form.</returns>
	private static RecipeStepForm From(RecipeStep step) =>
		new() { Text = LocalizedTextForm.From(step.Text), Minutes = step.Minutes, IsActive = step.IsActive };

	/// <summary>
	/// Builds one line to send.
	/// </summary>
	/// <param name="line">A line with a chosen ingredient.</param>
	/// <returns>The line.</returns>
	private static RecipeLine ToLine(RecipeLineForm line) =>
		new(line.IngredientId.GetValueOrDefault(), line.Quantity.GetValueOrDefault(), line.Unit, line.IsOptional, [.. line.SubstituteIds ?? []]);
	#endregion
}
