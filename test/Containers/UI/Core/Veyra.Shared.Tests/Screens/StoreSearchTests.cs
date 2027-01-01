namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks looking for shops by position and doing without one.
/// </summary>
public sealed class StoreSearchTests : AppContext
{
	#region Tests
	/// <summary>
	/// A search sends a rounded position and lists the shops found.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Find_WithPosition_SendsARoundedPosition()
	{
		Arrange();
		Phone.Position = new CoarsePosition(50.84671, 4.35243);
		Api.Answers[typeof(StoreSearchView)] = new StoreSearchView(
			[new StoreView(Guid.NewGuid(), 1, new StoreDetails(Guid.NewGuid(), "Corner Market", "Main Street 1", 50.85m, 4.35m, [], null, true, true), 0.4m)],
			false);
		var screen = Render<ShoppingPreferences>();
		var find = await screen.WaitForElementAsync("button.vy-find-stores");

		await find.ClickAsync(new MouseEventArgs());

		await screen.WaitForElementAsync("button.vy-choose");
		Assert.Contains("GET retail/stores?latitude=50.85&longitude=4.35&radiusKm=10", Api.Calls, StringComparer.Ordinal);
	}

	/// <summary>
	/// Without a position nothing is asked and the person is told why.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Find_WithoutPosition_SaysSoAndAsksNothing()
	{
		Arrange();
		var screen = Render<ShoppingPreferences>();
		var find = await screen.WaitForElementAsync("button.vy-find-stores");

		await find.ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains("position is not available", screen.Markup, StringComparison.Ordinal));
		Assert.DoesNotContain(Api.Calls, call => call.Contains("retail/stores", StringComparison.Ordinal));
		Assert.Contains("Search by name, town or postcode", screen.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// A search by text sends the text alone, without a position, and lists the shops found.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Search_ByText_SendsNoPosition()
	{
		Arrange();
		Phone.Position = new CoarsePosition(50.84671, 4.35243);
		Api.Answers[typeof(StoreSearchView)] = new StoreSearchView(
			[new StoreView(Guid.NewGuid(), 1, new StoreDetails(Guid.NewGuid(), "Corner Market", "Main Street 1", 50.85m, 4.35m, [], null, true, true), null)],
			false);
		var screen = Render<ShoppingPreferences>();
		await screen.WaitForElementAsync("input.vy-store-search");

		await screen.InvokeAsync(() => screen.Find("input.vy-store-search").ChangeAsync(" Sint Gillis "));
		await screen.InvokeAsync(() => screen.Find("button.vy-search-stores").ClickAsync(new MouseEventArgs()));

		await screen.WaitForElementAsync("button.vy-choose");
		Assert.Contains("GET retail/stores?search=Sint%20Gillis", Api.Calls, StringComparer.Ordinal);
	}

	/// <summary>
	/// A search that leaves shops out asks to refine it; a complete one does not.
	/// </summary>
	/// <param name="hasMore">Whether the server left shops out.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task Search_MoreShopsThanListed_AsksToRefine(bool hasMore)
	{
		Arrange();
		Api.Answers[typeof(StoreSearchView)] = new StoreSearchView(
			[new StoreView(Guid.NewGuid(), 1, new StoreDetails(Guid.NewGuid(), "Corner Market", "Main Street 1", 50.85m, 4.35m, [], null, true, true), null)],
			hasMore);
		var screen = Render<ShoppingPreferences>();
		await screen.WaitForElementAsync("input.vy-store-search");

		await screen.InvokeAsync(() => screen.Find("input.vy-store-search").ChangeAsync("Gillis"));
		await screen.InvokeAsync(() => screen.Find("button.vy-search-stores").ClickAsync(new MouseEventArgs()));

		await screen.WaitForElementAsync("button.vy-choose");
		Assert.Equal(hasMore, screen.Markup.Contains("Refine your search", StringComparison.Ordinal));
	}

	/// <summary>
	/// A text under two characters is not sent.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Search_OneCharacter_AsksNothing()
	{
		Arrange();
		var screen = Render<ShoppingPreferences>();
		await screen.WaitForElementAsync("input.vy-store-search");

		await screen.InvokeAsync(() => screen.Find("input.vy-store-search").ChangeAsync(" a "));
		await screen.InvokeAsync(() => screen.Find("button.vy-search-stores").ClickAsync(new MouseEventArgs()));

		await screen.WaitForAssertionAsync(() => Assert.Contains("at least 2 characters", screen.Markup, StringComparison.Ordinal));
		Assert.DoesNotContain(Api.Calls, call => call.Contains("retail/stores", StringComparison.Ordinal));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Answers with preferences that have no chosen shop.
	/// </summary>
	private void Arrange()
	{
		UseFakes();
		Api.Answers[typeof(ShoppingPreferencesView)] = new ShoppingPreferencesView(
			new ShoppingPreferenceDetails(DayOfWeek.Friday, new TimeOnly(18, 0), [], SalesChannel.Shelf, false, new TimeOnly(19, 0), false, true), 1);
	}
	#endregion
}
