namespace Veyra.Domain.Tests.Features.Meals;

using Veyra.Domain.Features.Catalog;
using Veyra.Domain.Features.Meals;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies what an exclusion of professional guidance keeps out of meals.
/// </summary>
public sealed class GuidanceExclusionTests
{
	#region Exclusion Tests
	/// <summary>
	/// Verifies that excluding the dairy group also excludes an ingredient declaring the milk allergen, and another exclusion does not.
	/// </summary>
	[Fact]
	public void Excludes_Dairy_AlsoExcludesTheMilkAllergen()
	{
		var butter = new IngredientDetails(new("Butter"), Nutrients.Zero, [Allergen.Milk], [], [], [], MeasureUnit.Gram, null, null, Aisle.Other, false, null);

		Assert.True(GuidanceExclusions.From(["Dairy"]).Excludes(Guid.CreateVersion7(), butter));
		Assert.False(GuidanceExclusions.From(["Peanuts"]).Excludes(Guid.CreateVersion7(), butter));
	}
	#endregion
}
