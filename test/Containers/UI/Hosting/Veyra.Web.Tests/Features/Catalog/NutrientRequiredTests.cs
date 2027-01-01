namespace Veyra.Web.Tests.Features.Catalog;

using Bunit;
using Veyra.Web.Features.Catalog;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that nutrition nobody typed is never saved as zero.
/// </summary>
public sealed class NutrientRequiredTests : PageTest
{
	#region Validation Tests
	/// <summary>
	/// A new record starts with empty nutrition, and each value must be typed.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Save_WithEmptyNutrients_IsRefused()
	{
		Api.Answer("GET api/v1/admin/catalog/ingredients", Samples.Page<object>());
		var cut = Render<Ingredients>();
		await Button(cut, "New").ClickAsync(new());
		Assert.All(cut.FindAll("fieldset input[inputmode=decimal]"), input => Assert.Equal(string.Empty, input.GetAttribute("value") ?? string.Empty));
		await cut.Find("#NameEn").ChangeAsync(new() { Value = "Leek" });

		await cut.Find("form:not([role=search])").SubmitAsync();

		string[] names = ["Energy (kcal)", "Protein (g)", "Carbohydrate (g)", "Sugars (g)", "Fat (g)", "Saturated fat (g)", "Fibre (g)", "Salt (g)"];
		await cut.WaitForAssertionAsync(() => Assert.All(names, name => Assert.Contains($"{name} is required.", cut.Markup, StringComparison.Ordinal)));
		Assert.DoesNotContain(Api.Calls, call => string.Equals(call.Method, "POST", StringComparison.Ordinal));
	}
	#endregion
}
