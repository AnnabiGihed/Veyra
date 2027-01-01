namespace Veyra.Web.Tests.Features.Retail;

using Bunit;
using Veyra.Web.Features.Retail;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the product form and its ingredient mapping against a fake API.
/// </summary>
public sealed class ProductsTests : PageTest
{
	#region Form Tests
	/// <summary>
	/// An empty name keeps the form open and sends nothing.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Save_WithoutName_ShowsValidationAndSendsNothing()
	{
		Api.Answer("GET api/v1/admin/retail/products", Samples.Page(Samples.Product()));
		Api.Answer("GET api/v1/admin/catalog/ingredients", Samples.Page(Samples.Ingredient()));
		Api.Answer($"PUT api/v1/admin/retail/products/{Samples.Id}", Samples.Product());
		var cut = Render<Products>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("Rice 1 kg", StringComparison.Ordinal));
		await Button(cut, "Edit Rice 1 kg").ClickAsync(new());
		await cut.Find("#Name").ChangeAsync(new() { Value = string.Empty });
		await cut.Find("form:not([role=search])").SubmitAsync();
		await cut.WaitForAssertionAsync(() => Assert.Contains("Name is required.", cut.Markup, StringComparison.Ordinal));
		Assert.DoesNotContain(Api.Calls, call => !string.Equals(call.Method, "GET", StringComparison.Ordinal));
		AssertLabelsAreBound(cut);
	}

	/// <summary>
	/// A changed product is sent with its ingredient and version.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Save_OfAChange_SendsTheMappingAndVersion()
	{
		Api.Answer("GET api/v1/admin/retail/products", Samples.Page(Samples.Product()));
		Api.Answer("GET api/v1/admin/catalog/ingredients", Samples.Page(Samples.Ingredient()));
		Api.Answer($"PUT api/v1/admin/retail/products/{Samples.Id}", Samples.Product());
		var cut = Render<Products>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("Rice 1 kg", StringComparison.Ordinal));
		await Button(cut, "Edit Rice 1 kg").ClickAsync(new());
		await cut.Find("form:not([role=search])").SubmitAsync();
		await cut.WaitForAssertionAsync(() => Assert.Contains(Api.Calls, call => string.Equals(call.Method, "PUT", StringComparison.Ordinal)));
		var sent = Api.Calls.Single(call => string.Equals(call.Method, "PUT", StringComparison.Ordinal));
		Assert.Equal($"api/v1/admin/retail/products/{Samples.Id}", sent.Path);
		Assert.Contains("\"expectedVersion\":6", sent.Body, StringComparison.Ordinal);
		Assert.Contains("\"ingredientId\":\"0193b000-0000-7000-8000-00000000aaaa\"", sent.Body, StringComparison.Ordinal);
	}
	#endregion
}
