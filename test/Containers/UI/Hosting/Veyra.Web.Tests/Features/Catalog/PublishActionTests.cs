namespace Veyra.Web.Tests.Features.Catalog;

using Bunit;
using Veyra.Web.Features.Catalog;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that a list offers only the state changes that the API accepts.
/// </summary>
public sealed class PublishActionTests : PageTest
{
	#region State Action Tests
	/// <summary>
	/// An ingredient on offer has nothing to publish; one that is not on offer cannot be withdrawn.
	/// </summary>
	/// <param name="status">The state.</param>
	/// <param name="canPublish">Whether Publish shows.</param>
	/// <param name="canWithdraw">Whether Withdraw shows.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData(CatalogStatus.Draft, true, false)]
	[InlineData(CatalogStatus.Published, false, true)]
	[InlineData(CatalogStatus.Withdrawn, true, false)]
	public async Task Ingredients_OfferTheChangesOfTheirState(CatalogStatus status, bool canPublish, bool canWithdraw)
	{
		Api.Answer("GET api/v1/admin/catalog/ingredients", Samples.Page(Samples.Ingredient() with { Status = status }));

		var cut = Render<Ingredients>();

		await AssertActionsAsync(cut, "Carrot", canPublish, canWithdraw);
	}

	/// <summary>
	/// A food follows the same rule as an ingredient.
	/// </summary>
	/// <param name="status">The state.</param>
	/// <param name="canPublish">Whether Publish shows.</param>
	/// <param name="canWithdraw">Whether Withdraw shows.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData(CatalogStatus.Draft, true, false)]
	[InlineData(CatalogStatus.Published, false, true)]
	public async Task Foods_OfferTheChangesOfTheirState(CatalogStatus status, bool canPublish, bool canWithdraw)
	{
		Api.Answer("GET api/v1/admin/catalog/foods", Samples.Page(Samples.Food() with { Status = status }));

		var cut = Render<Foods>();

		await AssertActionsAsync(cut, "Yoghurt", canPublish, canWithdraw);
	}

	/// <summary>
	/// A recipe on offer can be published again only when it has a newer version.
	/// </summary>
	/// <param name="status">The state.</param>
	/// <param name="number">The newest version.</param>
	/// <param name="canPublish">Whether Publish shows.</param>
	/// <param name="canWithdraw">Whether Withdraw shows.</param>
	/// <returns>A task that completes with the test.</returns>
	[Theory]
	[InlineData(CatalogStatus.Published, 1, false, true)]
	[InlineData(CatalogStatus.Published, 2, true, true)]
	[InlineData(CatalogStatus.Withdrawn, 1, true, false)]
	public async Task Recipes_OfferTheChangesOfTheirState(CatalogStatus status, int number, bool canPublish, bool canWithdraw)
	{
		Api.Answer("GET api/v1/admin/catalog/recipes", Samples.Page(Samples.Recipe() with { Status = status, Number = number, PublishedNumber = 1 }));

		var cut = Render<Recipes>();

		await AssertActionsAsync(cut, "Soup", canPublish, canWithdraw);
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks which state changes the row offers.
	/// </summary>
	/// <typeparam name="T">The type of the page.</typeparam>
	/// <param name="cut">The rendered page.</param>
	/// <param name="name">The name of the record.</param>
	/// <param name="canPublish">Whether Publish shows.</param>
	/// <param name="canWithdraw">Whether Withdraw shows.</param>
	/// <returns>A task that completes when the rows show.</returns>
	private static async Task AssertActionsAsync<T>(IRenderedComponent<T> cut, string name, bool canPublish, bool canWithdraw)
		where T : Microsoft.AspNetCore.Components.IComponent
	{
		await cut.WaitForAssertionAsync(() => Assert.NotEmpty(cut.FindAll($"button[aria-label=\"Edit {name}\"]"))).ConfigureAwait(false);
		Assert.Equal(canPublish, cut.FindAll($"button[aria-label=\"Publish {name}\"]").Count == 1);
		Assert.Equal(canWithdraw, cut.FindAll($"button[aria-label=\"Withdraw {name}\"]").Count == 1);
	}
	#endregion
}
