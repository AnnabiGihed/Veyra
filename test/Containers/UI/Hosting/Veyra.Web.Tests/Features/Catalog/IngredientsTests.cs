namespace Veyra.Web.Tests.Features.Catalog;

using System.Net;
using Bunit;
using Veyra.Web.Features.Catalog;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the ingredient page against a fake API.
/// </summary>
public sealed class IngredientsTests : PageTest
{
	#region Constants
	/// <summary>
	/// The route of the list.
	/// </summary>
	private const string List = "GET api/v1/admin/catalog/ingredients";
	#endregion

	#region Page Tests
	/// <summary>
	/// The grid shows that it loads until the API answers.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Render_BeforeTheAnswer_ShowsLoading()
	{
		var answer = new TaskCompletionSource<HttpResponseMessage>();
		Api.Answer(List, _ => answer.Task);

		var cut = Render<Ingredients>();

		await cut.WaitForAssertionAsync(() => Assert.NotEmpty(cut.FindAll(".rz-datatable-loading-content, .rz-datatable-loading")));
	}

	/// <summary>
	/// The rows of the first page show, asked with server paging.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Render_WithRecords_ListsThem()
	{
		Api.Answer(List, Samples.Page(Samples.Ingredient()));

		var cut = Render<Ingredients>();

		await cut.WaitForAssertionAsync(() => Assert.Contains("Carrot", cut.Markup, StringComparison.Ordinal));
		Assert.Contains(Api.Calls, call => call.Path.Contains("page=1&pageSize=20", StringComparison.Ordinal));
	}

	/// <summary>
	/// A refusal of the API shows as a readable message with its code.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Render_WhenTheApiRefuses_ShowsTheError()
	{
		Refuse(List, "Catalog.Ingredient.Refused", "Not now.");

		var cut = Render<Ingredients>();

		await cut.WaitForAssertionAsync(() => Assert.Contains("Not now.", cut.Find("[role=alert]").TextContent, StringComparison.Ordinal));
		Assert.Contains("Catalog.Ingredient.Refused", cut.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// An empty required field keeps the form open and sends nothing.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Save_WithoutName_ShowsValidationAndSendsNothing()
	{
		Api.Answer(List, Samples.Page<object>());
		var cut = Render<Ingredients>();
		await Button(cut, "New").ClickAsync(new());

		await cut.Find("form:not([role=search])").SubmitAsync();

		await cut.WaitForAssertionAsync(() => Assert.Contains("Name (English) is required.", cut.Markup, StringComparison.Ordinal));
		Assert.DoesNotContain(Api.Calls, call => string.Equals(call.Method, "POST", StringComparison.Ordinal));
		AssertLabelsAreBound(cut);
	}

	/// <summary>
	/// A changed ingredient is sent with the version it was read at, and the list shows again.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Save_OfAChange_SendsTheVersionAndReturnsToTheList()
	{
		Api.Answer(List, Samples.Page(Samples.Ingredient()));
		Api.Answer($"{List}/{Samples.Id}", Samples.Ingredient());
		Api.Answer($"PUT api/v1/admin/catalog/ingredients/{Samples.Id}", Samples.Ingredient());
		var cut = Render<Ingredients>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("Carrot", StringComparison.Ordinal));
		await Button(cut, "Edit Carrot").ClickAsync(new());
		await cut.Find("#NameEn").ChangeAsync(new() { Value = "Red carrot" });

		await cut.Find("form:not([role=search])").SubmitAsync();

		await cut.WaitForAssertionAsync(() => Assert.Contains(Api.Calls, call => string.Equals(call.Method, "PUT", StringComparison.Ordinal)));
		var sent = Api.Calls.First(call => string.Equals(call.Method, "PUT", StringComparison.Ordinal)).Body;
		Assert.Contains("\"expectedVersion\":3", sent, StringComparison.Ordinal);
		Assert.Contains("Red carrot", sent, StringComparison.Ordinal);
		await cut.WaitForAssertionAsync(() => Assert.NotEmpty(cut.FindAll(".rz-data-grid")));
	}

	/// <summary>
	/// A version conflict keeps the form open with what was typed.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Save_OnAConflict_KeepsTheForm()
	{
		Api.Answer(List, Samples.Page(Samples.Ingredient()));
		Api.Answer($"{List}/{Samples.Id}", Samples.Ingredient());
		Refuse($"PUT api/v1/admin/catalog/ingredients/{Samples.Id}", "Catalog.Version.Conflict", "Someone else changed it.");
		var cut = Render<Ingredients>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("Carrot", StringComparison.Ordinal));
		await Button(cut, "Edit Carrot").ClickAsync(new());

		await cut.Find("form:not([role=search])").SubmitAsync();

		await cut.WaitForAssertionAsync(() => Assert.Contains("Someone else changed it.", cut.Markup, StringComparison.Ordinal));
		Assert.NotEmpty(cut.FindAll("#NameEn"));
	}

	/// <summary>
	/// Publishing calls the publication route and reads the list again.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Publish_CallsTheRouteAndReloads()
	{
		Api.Answer(List, Samples.Page(Samples.Ingredient()));
		Api.Answer($"POST api/v1/admin/catalog/ingredients/{Samples.Id}/publish", _ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent)));
		var cut = Render<Ingredients>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("Carrot", StringComparison.Ordinal));
		var reads = Api.Calls.Count(call => string.Equals(call.Method, "GET", StringComparison.Ordinal));

		await Button(cut, "Publish Carrot").ClickAsync(new());

		await cut.WaitForAssertionAsync(() => Assert.True(Api.Calls.Count(call => string.Equals(call.Method, "GET", StringComparison.Ordinal)) > reads));
		Assert.Contains(Api.Calls, call => call.Path.EndsWith("/publish", StringComparison.Ordinal));
	}
	#endregion
}
