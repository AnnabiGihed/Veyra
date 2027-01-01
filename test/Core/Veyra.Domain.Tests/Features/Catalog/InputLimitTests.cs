namespace Veyra.Domain.Tests.Features.Catalog;

using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Health;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the limits of catalogue content and the words that name an exclusion.
/// </summary>
public sealed class InputLimitTests
{
	#region Recipe Tests
	/// <summary>
	/// Verifies that a recipe beyond one of its limits is not valid.
	/// </summary>
	/// <param name="quantity">The amount of the only line.</param>
	/// <param name="lines">The number of lines.</param>
	/// <param name="substitutes">The substitutes of each line.</param>
	/// <param name="steps">The number of steps.</param>
	/// <param name="isValid">The expected verdict.</param>
	[Theory]
	[InlineData(100000, 60, 10, 40, true)]
	[InlineData(100001, 1, 0, 1, false)]
	[InlineData(1, 61, 0, 1, false)]
	[InlineData(1, 1, 11, 1, false)]
	[InlineData(1, 1, 0, 41, false)]
	public void IsValid_RecipeLimits_AreEnforced(int quantity, int lines, int substitutes, int steps, bool isValid)
	{
		var line = new RecipeLine(Guid.CreateVersion7(), quantity, MeasureUnit.Gram, false, [.. Enumerable.Range(0, substitutes).Select(_ => Guid.CreateVersion7())]);
		var step = new RecipeStep(new LocalizedText("Cook"), 1, true);
		var content = new RecipeContent(new LocalizedText("Big"), Cuisine.Other, 1, [MealKind.Dinner], [.. Enumerable.Repeat(line, lines)], [.. Enumerable.Repeat(step, steps)], [], 0, 0, 0, 0, []);

		Assert.Equal(isValid, content.IsValid);
	}
	#endregion

	#region Vocabulary Tests
	/// <summary>
	/// Verifies that everyday words in three languages name one value and an unknown word names none.
	/// </summary>
	/// <param name="term">The word.</param>
	/// <param name="expected">The value.</param>
	[Theory]
	[InlineData("lactose", "Dairy")]
	[InlineData("porc", "Pork")]
	[InlineData("varkensvlees", "Pork")]
	[InlineData("kryptonite", null)]
	public void Find_Alias_GivesTheValue(string term, string? expected) =>
		Assert.Equal(expected, GuidanceVocabulary.Find(term)?.Value);
	#endregion
}
