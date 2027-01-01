namespace Veyra.Web.Tests.Features.Retail;

using Bunit;
using Veyra.Web.Features.Retail;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that every store can be chosen for a price, however many there are.
/// </summary>
public sealed class StoreChoiceTests : PageTest
{
	#region Search Tests
	/// <summary>
	/// A search for a store is answered by the server.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task StoreSearch_AsksTheApi()
	{
		Api.Answer("GET api/v1/admin/retail/observations", Samples.Page<object>());
		Api.Answer("GET api/v1/admin/retail/stores", Samples.Page(Samples.Store()));
		var cut = Render<Observations>();
		await Button(cut, "Add verified price").ClickAsync(new());
		await cut.Find("#StoreSearch").ChangeAsync(new() { Value = "Gent zuid" });

		await cut.Find("form[role=search]").SubmitAsync();

		await cut.WaitForAssertionAsync(() => Assert.Contains(Api.Calls, call => string.Equals(call.Path, "api/v1/admin/retail/stores?pageSize=100&search=Gent%20zuid", StringComparison.Ordinal)));
	}

	/// <summary>
	/// The store of a replaced observation is read by itself, so it shows by name beyond the first page.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Replace_OfAStoreBeyondTheFirstPage_ShowsItByName()
	{
		var other = new Guid("0193b000-0000-7000-8000-00000000bbbb");
		var observation = Samples.Observation() with { StoreId = other, ChainId = null, PriceZone = null };
		Api.Answer("GET api/v1/admin/retail/observations", Samples.Page(observation));
		Api.Answer("GET api/v1/admin/retail/stores", Samples.Page<object>());
		Api.Answer($"GET api/v1/admin/retail/stores/{other}", Samples.Store() with { Id = other });
		var cut = Render<Observations>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("5400000000000", StringComparison.Ordinal));

		await Button(cut, "Replace price of 5400000000000").ClickAsync(new());

		await cut.WaitForAssertionAsync(() => Assert.Contains("Colruyt Gent", cut.Markup, StringComparison.Ordinal));
	}
	#endregion
}
