namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Platform;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks looking for shops by position, and the suggestions while typing.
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
	/// Verifies that a server failure is shown at the button, without sending the person to the phone settings.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Find_ServerFails_SaysSoWithoutPhoneSettings()
	{
		UseFakes();
		Phone.Position = new CoarsePosition(50.85, 4.35);
		var screen = Render<ShoppingPreferences>();
		var button = await screen.WaitForElementAsync("button.vy-find-stores");
		Api.Failure = new ApiError(500, "Http.500", "Broken.");

		await button.ClickAsync(new MouseEventArgs());

		await screen.WaitForElementAsync("p.vy-nearby-problem[role=alert]");
		Assert.Empty(screen.FindAll("button.vy-location-settings"));
	}

	/// <summary>
	/// Without a position nothing is asked and the person is told why.
	/// </summary>
	/// <param name="problem">Why the phone gives no position.</param>
	/// <param name="expected">What the person is told.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(LocationProblem.NotAllowed, "may not use your location")]
	[InlineData(LocationProblem.SwitchedOff, "is switched off")]
	[InlineData(LocationProblem.NotFound, "found no position")]
	public async Task Find_WithoutPosition_SaysWhyAndAsksNothing(LocationProblem problem, string expected)
	{
		Arrange();
		Phone.LocationProblem = problem;
		var screen = Render<ShoppingPreferences>();
		var find = await screen.WaitForElementAsync("button.vy-find-stores");

		await find.ClickAsync(new MouseEventArgs());

		await screen.WaitForAssertionAsync(() => Assert.Contains(expected, screen.Find(".vy-stores [role=alert]").TextContent, StringComparison.Ordinal));
		Assert.DoesNotContain(Api.Calls, call => call.Contains("retail/stores", StringComparison.Ordinal));
		Assert.Contains("search by name, town or postcode", screen.Markup, StringComparison.Ordinal);
		await screen.Find("button.vy-location-settings").ClickAsync(new MouseEventArgs());
		Assert.Equal(problem, Phone.OpenedSettings);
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

		await screen.InvokeAsync(() => screen.Find("input.vy-store-search").InputAsync(" Sint Gillis "));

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

		await screen.InvokeAsync(() => screen.Find("input.vy-store-search").InputAsync("Gillis"));

		await screen.WaitForElementAsync("button.vy-choose");
		Assert.Equal(hasMore, screen.Markup.Contains("Refine your search", StringComparison.Ordinal));
	}

	/// <summary>
	/// A text under three characters is not sent and is no mistake.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Search_TwoCharacters_AsksNothing()
	{
		Arrange();
		var screen = Render<ShoppingPreferences>();
		await screen.WaitForElementAsync("input.vy-store-search");

		await screen.InvokeAsync(() => screen.Find("input.vy-store-search").InputAsync(" ab "));

		Assert.DoesNotContain(Api.Calls, call => call.Contains("retail/stores", StringComparison.Ordinal));
		Assert.Empty(screen.FindAll("[role=alert]"));
	}

	/// <summary>
	/// While someone types on, only the text they end with is sent.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Search_TypedOn_AsksOnceForTheWholeText()
	{
		Arrange();
		Api.Answers[typeof(StoreSearchView)] = new StoreSearchView([], false);
		var screen = Render<ShoppingPreferences>();
		await screen.WaitForElementAsync("input.vy-store-search");

		var first = screen.InvokeAsync(() => screen.Find("input.vy-store-search").InputAsync("col"));
		await screen.InvokeAsync(() => screen.Find("input.vy-store-search").InputAsync("colruyt"));
		await first;

		await screen.WaitForAssertionAsync(() => Assert.Contains("No known shop matches", screen.Markup, StringComparison.Ordinal));
		var asked = Assert.Single(Api.Calls, call => call.Contains("retail/stores", StringComparison.Ordinal));
		Assert.EndsWith("search=colruyt", asked, StringComparison.Ordinal);
	}

	/// <summary>
	/// A search without an answer says so by the field and can be tried again; it does not claim that no shop matches.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Search_ServerFails_OffersToTryAgain()
	{
		Arrange();
		var screen = Render<ShoppingPreferences>();
		await screen.WaitForElementAsync("input.vy-store-search");
		Api.Failure = new ApiError(503, "Http.503", "Away.");

		await screen.InvokeAsync(() => screen.Find("input.vy-store-search").InputAsync("colruyt"));

		await screen.WaitForElementAsync("button.vy-search-again");
		Assert.DoesNotContain("No known shop matches", screen.Markup, StringComparison.Ordinal);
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
