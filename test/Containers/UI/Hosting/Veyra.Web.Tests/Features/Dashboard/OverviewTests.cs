namespace Veyra.Web.Tests.Features.Dashboard;

using Bunit;
using Veyra.Web.Features.Dashboard;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the counts and import state of the overview against a fake API.
/// </summary>
public sealed class OverviewTests : PageTest
{
	#region Overview Tests
	/// <summary>
	/// The overview shows that it loads until the API answers.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Render_BeforeTheAnswer_ShowsLoading()
	{
		var answer = new TaskCompletionSource<HttpResponseMessage>();
		Api.Answer("GET api/v1/admin/catalog/ingredients", _ => answer.Task);

		var cut = Render<Overview>();

		await cut.WaitForAssertionAsync(() => Assert.Equal("Loading.", cut.Find("[role=status]").TextContent.Trim()));
	}

	/// <summary>
	/// The overview shows the totals, the last good import and the failures.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Render_WithData_ShowsCountsLastGoodImportAndFailures()
	{
		foreach (var list in (string[])["catalog/ingredients", "catalog/foods", "catalog/recipes", "retail/stores", "retail/products", "retail/observations"])
		{
			Api.Answer($"GET api/v1/admin/{list}", new PageResult<object>([], 1, 1, 42));
		}

		Api.Answer("GET api/v1/admin/retail/imports", Samples.Page(Samples.Run(ImportState.Succeeded), Samples.Run(ImportState.Failed)));

		var cut = Render<Overview>();

		await cut.WaitForAssertionAsync(() => Assert.Equal(6, cut.FindAll("dd").Count(cell => string.Equals(cell.TextContent, "42", StringComparison.Ordinal))));
		Assert.Contains("8 accepted", cut.Markup, StringComparison.Ordinal);
		Assert.Contains("Retail.Import.Unreachable", cut.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// Counts that cannot be read show as unknown, with the reason.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Render_WhenTheApiCannotBeReached_ShowsTheErrorAndUnknownCounts()
	{
		var cut = Render<Overview>();

		await cut.WaitForAssertionAsync(() => Assert.NotEmpty(cut.FindAll("[role=alert]")));
		Assert.Contains("Unknown", cut.Markup, StringComparison.Ordinal);
	}
	#endregion
}
