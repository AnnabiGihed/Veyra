namespace Veyra.Web.Tests.Features.Catalog;

using Bunit;
using Veyra.Web.Features.Catalog;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the food form against a fake API.
/// </summary>
public sealed class FoodsTests : PageTest
{
	#region Form Tests
	/// <summary>
	/// An empty name keeps the form open and sends nothing.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Save_WithoutName_ShowsValidationAndSendsNothing()
	{
		Api.Answer("GET api/v1/admin/catalog/foods", Samples.Page<object>());
		Api.Answer("GET api/v1/admin/catalog/ingredients", Samples.Page(Samples.Ingredient()));
		var cut = Render<Foods>();
		await Button(cut, "New").ClickAsync(new());
		await cut.Find("form:not([role=search])").SubmitAsync();
		await cut.WaitForAssertionAsync(() => Assert.Contains("Name (English) is required.", cut.Markup, StringComparison.Ordinal));
		Assert.DoesNotContain(Api.Calls, call => !string.Equals(call.Method, "GET", StringComparison.Ordinal));
		AssertLabelsAreBound(cut);
	}

	/// <summary>
	/// A changed food is sent with its version and ingredient.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Save_OfAChange_SendsTheVersionAndTheIngredient()
	{
		Api.Answer("GET api/v1/admin/catalog/foods", Samples.Page(Samples.Food()));
		Api.Answer("GET api/v1/admin/catalog/ingredients", Samples.Page(Samples.Ingredient()));
		Api.Answer($"GET api/v1/admin/catalog/foods/{Samples.Id}", Samples.Food());
		Api.Answer($"PUT api/v1/admin/catalog/foods/{Samples.Id}", Samples.Food());
		var cut = Render<Foods>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("Yoghurt", StringComparison.Ordinal));
		await Button(cut, "Edit Yoghurt").ClickAsync(new());
		await cut.Find("form:not([role=search])").SubmitAsync();
		await cut.WaitForAssertionAsync(() => Assert.Contains(Api.Calls, call => string.Equals(call.Method, "PUT", StringComparison.Ordinal)));
		var sent = Api.Calls.Single(call => string.Equals(call.Method, "PUT", StringComparison.Ordinal));
		Assert.Equal($"api/v1/admin/catalog/foods/{Samples.Id}", sent.Path);
		Assert.Contains("\"expectedVersion\":2", sent.Body, StringComparison.Ordinal);
		Assert.Contains("0193b000-0000-7000-8000-00000000aaaa", sent.Body, StringComparison.Ordinal);
	}
	#endregion
}
