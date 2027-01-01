namespace Veyra.Web.Tests.Features.Catalog;

using Bunit;
using Veyra.Web.Features.Catalog;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the recipe form and the computed nutrition against a fake API.
/// </summary>
public sealed class RecipesTests : PageTest
{
	#region Form Tests
	/// <summary>
	/// The form shows both content versions and the values the API computed.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Edit_OfAPublishedRecipe_ShowsVersionsAndComputedNutrition()
	{
		Api.Answer("GET api/v1/admin/catalog/recipes", Samples.Page(Samples.Recipe()));
		Api.Answer("GET api/v1/admin/catalog/ingredients", Samples.Page(Samples.Ingredient()));
		Api.Answer($"GET api/v1/admin/catalog/recipes/{Samples.Id}", Samples.Recipe());
		Api.Answer($"PUT api/v1/admin/catalog/recipes/{Samples.Id}", Samples.Recipe());
		Api.Answer($"GET api/v1/recipes/{Samples.Id}", new PublishedRecipeView(1, Samples.Values, [Allergen.Celery]));
		var cut = Render<Recipes>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("Soup", StringComparison.Ordinal));
		await Button(cut, "Edit Soup").ClickAsync(new());

		await cut.WaitForAssertionAsync(() => Assert.Contains("2, published 1", cut.Markup, StringComparison.Ordinal));
		Assert.Contains("100 kcal", cut.Markup, StringComparison.Ordinal);
		Assert.Contains("Celery", cut.Find("section[aria-label='Computed nutrition']").TextContent, StringComparison.Ordinal);
		AssertLabelsAreBound(cut);
	}

	/// <summary>
	/// An empty name keeps the form open and sends nothing.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Save_WithoutName_ShowsValidationAndSendsNothing()
	{
		Api.Answer("GET api/v1/admin/catalog/recipes", Samples.Page<object>());
		Api.Answer("GET api/v1/admin/catalog/ingredients", Samples.Page(Samples.Ingredient()));
		var cut = Render<Recipes>();
		await Button(cut, "New").ClickAsync(new());
		await cut.Find("form:not([role=search])").SubmitAsync();
		await cut.WaitForAssertionAsync(() => Assert.Contains("Name (English) is required.", cut.Markup, StringComparison.Ordinal));
		Assert.DoesNotContain(Api.Calls, call => !string.Equals(call.Method, "GET", StringComparison.Ordinal));
		AssertLabelsAreBound(cut);
	}

	/// <summary>
	/// A changed recipe is sent whole, with the version it was read at.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Save_OfAChange_SendsTheLinesStepsAndVersion()
	{
		Api.Answer("GET api/v1/admin/catalog/recipes", Samples.Page(Samples.Recipe()));
		Api.Answer("GET api/v1/admin/catalog/ingredients", Samples.Page(Samples.Ingredient()));
		Api.Answer($"GET api/v1/admin/catalog/recipes/{Samples.Id}", Samples.Recipe());
		Api.Answer($"PUT api/v1/admin/catalog/recipes/{Samples.Id}", Samples.Recipe());
		Api.Answer($"GET api/v1/recipes/{Samples.Id}", new PublishedRecipeView(1, Samples.Values, [Allergen.Celery]));
		var cut = Render<Recipes>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("Soup", StringComparison.Ordinal));
		await Button(cut, "Edit Soup").ClickAsync(new());
		await cut.Find("form:not([role=search])").SubmitAsync();
		await cut.WaitForAssertionAsync(() => Assert.Contains(Api.Calls, call => string.Equals(call.Method, "PUT", StringComparison.Ordinal)));
		var sent = Api.Calls.Single(call => string.Equals(call.Method, "PUT", StringComparison.Ordinal));
		Assert.Equal($"api/v1/admin/catalog/recipes/{Samples.Id}", sent.Path);
		Assert.Contains("\"expectedVersion\":4", sent.Body, StringComparison.Ordinal);
		Assert.Contains("\"lines\":[{", sent.Body, StringComparison.Ordinal);
		Assert.Contains("Boil", sent.Body, StringComparison.Ordinal);
		Assert.Contains("\"storageRules\":[{", sent.Body, StringComparison.Ordinal);
	}
	#endregion
}
