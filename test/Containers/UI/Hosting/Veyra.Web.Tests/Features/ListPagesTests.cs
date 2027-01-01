namespace Veyra.Web.Tests.Features;

using Bunit;
using Microsoft.AspNetCore.Components;
using Veyra.Web.Features.Audit;
using Veyra.Web.Features.Catalog;
using Veyra.Web.Features.Retail;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the loading, list and error states of every list page.
/// </summary>
public sealed class ListPagesTests : PageTest
{
	#region Loading And Errors
	/// <summary>
	/// Every list shows that it loads until the API answers.
	/// </summary>
	/// <param name="page">The page.</param>
	/// <param name="route">The route of its list.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData(typeof(Ingredients), "GET api/v1/admin/catalog/ingredients")]
	[InlineData(typeof(Foods), "GET api/v1/admin/catalog/foods")]
	[InlineData(typeof(Recipes), "GET api/v1/admin/catalog/recipes")]
	[InlineData(typeof(Stores), "GET api/v1/admin/retail/stores")]
	[InlineData(typeof(Products), "GET api/v1/admin/retail/products")]
	[InlineData(typeof(Sources), "GET api/v1/admin/retail/sources")]
	[InlineData(typeof(Observations), "GET api/v1/admin/retail/observations")]
	[InlineData(typeof(ImportRuns), "GET api/v1/admin/retail/imports")]
	[InlineData(typeof(AuditLog), "GET api/v1/admin/audit")]
	public async Task Render_BeforeTheAnswer_ShowsLoading(Type page, string route)
	{
		var answer = new TaskCompletionSource<HttpResponseMessage>();
		Api.Answer(route, _ => answer.Task);

		var cut = Render(Show(page));

		await cut.WaitForAssertionAsync(() => Assert.NotEmpty(cut.FindAll(".rz-datatable-loading-content, .rz-datatable-loading")));
	}

	/// <summary>
	/// A refusal of the API shows as a readable message on every list.
	/// </summary>
	/// <param name="page">The page.</param>
	/// <param name="route">The route of its list.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData(typeof(Ingredients), "GET api/v1/admin/catalog/ingredients")]
	[InlineData(typeof(Foods), "GET api/v1/admin/catalog/foods")]
	[InlineData(typeof(Recipes), "GET api/v1/admin/catalog/recipes")]
	[InlineData(typeof(Stores), "GET api/v1/admin/retail/stores")]
	[InlineData(typeof(Products), "GET api/v1/admin/retail/products")]
	[InlineData(typeof(Sources), "GET api/v1/admin/retail/sources")]
	[InlineData(typeof(Observations), "GET api/v1/admin/retail/observations")]
	[InlineData(typeof(ImportRuns), "GET api/v1/admin/retail/imports")]
	[InlineData(typeof(AuditLog), "GET api/v1/admin/audit")]
	public async Task Render_WhenTheApiRefuses_ShowsTheError(Type page, string route)
	{
		Refuse(route, "Test.Refused", "Not now.");

		var cut = Render(Show(page));

		await cut.WaitForAssertionAsync(() => Assert.Contains("Not now.", cut.Find("[role=alert]").TextContent, StringComparison.Ordinal));
	}
	#endregion

	#region Lists
	/// <summary>
	/// The Ingredients page lists what the API answers, asked page by page.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Ingredients_WithRecords_ListsThem()
	{
		Api.Answer("GET api/v1/admin/catalog/ingredients", Samples.Page(Samples.Ingredient()));

		var cut = Render<Ingredients>();

		await cut.WaitForAssertionAsync(() => Assert.Contains("Carrot", cut.Markup, StringComparison.Ordinal));
		Assert.Contains(Api.Calls, call => call.Path.Contains("page=1&pageSize=20", StringComparison.Ordinal));
	}

	/// <summary>
	/// The Foods page lists what the API answers, asked page by page.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Foods_WithRecords_ListsThem()
	{
		Api.Answer("GET api/v1/admin/catalog/foods", Samples.Page(Samples.Food()));

		var cut = Render<Foods>();

		await cut.WaitForAssertionAsync(() => Assert.Contains("Yoghurt", cut.Markup, StringComparison.Ordinal));
		Assert.Contains(Api.Calls, call => call.Path.Contains("page=1&pageSize=20", StringComparison.Ordinal));
	}

	/// <summary>
	/// The Recipes page lists what the API answers, asked page by page.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Recipes_WithRecords_ListsThem()
	{
		Api.Answer("GET api/v1/admin/catalog/recipes", Samples.Page(Samples.Recipe()));

		var cut = Render<Recipes>();

		await cut.WaitForAssertionAsync(() => Assert.Contains("Soup", cut.Markup, StringComparison.Ordinal));
		Assert.Contains(Api.Calls, call => call.Path.Contains("page=1&pageSize=20", StringComparison.Ordinal));
	}

	/// <summary>
	/// The Stores page lists what the API answers, asked page by page.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Stores_WithRecords_ListsThem()
	{
		Api.Answer("GET api/v1/admin/retail/stores", Samples.Page(Samples.Store()));

		var cut = Render<Stores>();

		await cut.WaitForAssertionAsync(() => Assert.Contains("Colruyt Gent", cut.Markup, StringComparison.Ordinal));
		Assert.Contains(Api.Calls, call => call.Path.Contains("page=1&pageSize=20", StringComparison.Ordinal));
	}

	/// <summary>
	/// The Products page lists what the API answers, asked page by page.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Products_WithRecords_ListsThem()
	{
		Api.Answer("GET api/v1/admin/retail/products", Samples.Page(Samples.Product()));

		var cut = Render<Products>();

		await cut.WaitForAssertionAsync(() => Assert.Contains("Rice 1 kg", cut.Markup, StringComparison.Ordinal));
		Assert.Contains(Api.Calls, call => call.Path.Contains("page=1&pageSize=20", StringComparison.Ordinal));
	}

	/// <summary>
	/// The Sources page lists what the API answers, asked page by page.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Sources_WithRecords_ListsThem()
	{
		Api.Answer("GET api/v1/admin/retail/sources", Samples.Page(Samples.Source()));

		var cut = Render<Sources>();

		await cut.WaitForAssertionAsync(() => Assert.Contains("open-prices", cut.Markup, StringComparison.Ordinal));
		Assert.Contains(Api.Calls, call => call.Path.Contains("page=1&pageSize=20", StringComparison.Ordinal));
	}

	/// <summary>
	/// The Observations page lists what the API answers, asked page by page.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Observations_WithRecords_ListsThem()
	{
		Api.Answer("GET api/v1/admin/retail/observations", Samples.Page(Samples.Observation()));

		var cut = Render<Observations>();

		await cut.WaitForAssertionAsync(() => Assert.Contains("5400000000000", cut.Markup, StringComparison.Ordinal));
		Assert.Contains(Api.Calls, call => call.Path.Contains("page=1&pageSize=20", StringComparison.Ordinal));
	}

	/// <summary>
	/// The ImportRuns page lists what the API answers, asked page by page.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task ImportRuns_WithRecords_ListsThem()
	{
		Api.Answer("GET api/v1/admin/retail/imports", Samples.Page(Samples.Run(ImportState.Succeeded)));

		var cut = Render<ImportRuns>();

		await cut.WaitForAssertionAsync(() => Assert.Contains("open-prices", cut.Markup, StringComparison.Ordinal));
		Assert.Contains(Api.Calls, call => call.Path.Contains("page=1&pageSize=20", StringComparison.Ordinal));
	}

	/// <summary>
	/// The AuditLog page lists what the API answers, asked page by page.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task AuditLog_WithRecords_ListsThem()
	{
		Api.Answer("GET api/v1/admin/audit", Samples.Page(Samples.Audit()));

		var cut = Render<AuditLog>();

		await cut.WaitForAssertionAsync(() => Assert.Contains("Published", cut.Markup, StringComparison.Ordinal));
		Assert.Contains(Api.Calls, call => call.Path.Contains("page=1&pageSize=20", StringComparison.Ordinal));
	}

	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the markup of a page that is named by its type.
	/// </summary>
	/// <param name="page">The page.</param>
	/// <returns>The fragment.</returns>
	private static RenderFragment Show(Type page) => builder =>
	{
		builder.OpenComponent(0, page);
		builder.CloseComponent();
	};
	#endregion
}
