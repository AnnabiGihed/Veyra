namespace Veyra.Domain.Tests.Features.Catalog;

using Veyra.Domain.Features.Catalog;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the limits of nutrient values per 100 grams or millilitres.
/// </summary>
public sealed class PerHundredLimitTests
{
	#region Nutrient Tests
	/// <summary>
	/// Verifies the energy and gram limits.
	/// </summary>
	/// <param name="kcal">The energy.</param>
	/// <param name="grams">The grams of one nutrient.</param>
	/// <param name="isValid">True when accepted.</param>
	[Theory]
	[InlineData(0, 0, true)]
	[InlineData(1000, 100, true)]
	[InlineData(1001, 0, false)]
	[InlineData(-1, 0, false)]
	[InlineData(100, 101, false)]
	[InlineData(100, -1, false)]
	public void IsValidPerHundred_Limits_AreEnforced(int kcal, int grams, bool isValid)
	{
		var nutrients = Nutrients.Zero with { Kcal = kcal, Salt = grams };

		Assert.Equal(isValid, nutrients.IsValidPerHundred);
	}

	/// <summary>
	/// Verifies that a food refuses values above the limits.
	/// </summary>
	[Fact]
	public void Create_FoodAboveLimits_IsRefused()
	{
		var details = new FoodDetails(
			new LocalizedText("Heavy"),
			null,
			null,
			Nutrients.Zero with { Fat = 101 },
			100,
			MeasureUnit.Gram,
			[],
			null,
			null);

		var created = Food.Create(details, Veyra.Domain.Features.Accounts.AccountId.New());

		Assert.Equal(CatalogErrors.FoodInvalid, created.Error);
	}
	#endregion
}
