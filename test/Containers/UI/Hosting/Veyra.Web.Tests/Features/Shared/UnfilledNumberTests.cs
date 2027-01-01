namespace Veyra.Web.Tests.Features.Shared;

using Bunit;
using Veyra.Web.Features.Catalog;
using Veyra.Web.Features.Retail;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that a new form holds no made-up zero where staff must give a number.
/// </summary>
public sealed class UnfilledNumberTests : PageTest
{
	#region Required Number Tests
	/// <summary>
	/// A new store has no position until one is given.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task NewStore_WithoutPosition_IsRefused()
	{
		Api.Answer("GET api/v1/admin/retail/stores", Samples.Page<object>());
		var cut = Render<Stores>();
		await Button(cut, "New").ClickAsync(new());

		await cut.Find("form").SubmitAsync();

		Assert.Contains("Latitude is required.", cut.Markup, StringComparison.Ordinal);
		Assert.Contains("Longitude is required.", cut.Markup, StringComparison.Ordinal);
		Assert.DoesNotContain(Api.Calls, call => string.Equals(call.Method, "POST", StringComparison.Ordinal));
	}

	/// <summary>
	/// A new price has no amount until one is given.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task NewPrice_WithoutAmount_IsRefused()
	{
		Api.Answer("GET api/v1/admin/retail/observations", Samples.Page<object>());
		Api.Answer("GET api/v1/admin/retail/stores", Samples.Page<object>());
		var cut = Render<Observations>();
		await Button(cut, "Add verified price").ClickAsync(new());

		await cut.WaitForAssertionAsync(() => Assert.NotEmpty(cut.FindAll("#PriceEur")));
		await cut.Find("form:not([role=search])").SubmitAsync();

		Assert.Contains("Price in euro, VAT included is required.", cut.Markup, StringComparison.Ordinal);
		Assert.DoesNotContain(Api.Calls, call => string.Equals(call.Method, "POST", StringComparison.Ordinal));
	}

	/// <summary>
	/// A new ingredient line of a recipe has no quantity until one is given.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task NewRecipeLine_WithoutQuantity_IsRefused()
	{
		Api.Answer("GET api/v1/admin/catalog/recipes", Samples.Page<object>());
		Api.Answer("GET api/v1/admin/catalog/ingredients", Samples.Page(Samples.Ingredient()));
		var cut = Render<Recipes>();
		await Button(cut, "New").ClickAsync(new());
		await cut.WaitForAssertionAsync(() => Assert.NotEmpty(cut.FindAll("form:not([role=search])")));
		await Button(cut, "Add ingredient").ClickAsync(new());

		await cut.Find("form:not([role=search])").SubmitAsync();

		Assert.Contains("Quantity is required.", cut.Markup, StringComparison.Ordinal);
		Assert.DoesNotContain(Api.Calls, call => string.Equals(call.Method, "POST", StringComparison.Ordinal));
	}
	#endregion
}
