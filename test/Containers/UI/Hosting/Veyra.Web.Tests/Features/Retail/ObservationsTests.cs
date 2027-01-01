namespace Veyra.Web.Tests.Features.Retail;

using Bunit;
using Veyra.Web.Features.Retail;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the recording and replacement of verified prices against a fake API.
/// </summary>
public sealed class ObservationsTests : PageTest
{
	#region Form Tests
	/// <summary>
	/// A price without the time it was seen is not sent.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Save_WithoutTheObservedTime_ShowsValidationAndSendsNothing()
	{
		Api.Answer("GET api/v1/admin/retail/observations", Samples.Page<object>());
		Api.Answer("GET api/v1/admin/retail/stores", Samples.Page(Samples.Store()));
		var cut = Render<Observations>();
		await Button(cut, "Add verified price").ClickAsync(new());
		await cut.Find("form:not([role=search])").SubmitAsync();
		await cut.WaitForAssertionAsync(() => Assert.Contains("The time of the observation is required.", cut.Markup, StringComparison.Ordinal));
		Assert.DoesNotContain(Api.Calls, call => !string.Equals(call.Method, "GET", StringComparison.Ordinal));
		AssertLabelsAreBound(cut);
	}

	/// <summary>
	/// A correction is posted to the observation it replaces.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Save_OfAReplacement_PostsToTheReplacedObservation()
	{
		Api.Answer("GET api/v1/admin/retail/observations", Samples.Page(Samples.Observation()));
		Api.Answer("GET api/v1/admin/retail/stores", Samples.Page(Samples.Store()));
		Api.Answer($"POST api/v1/admin/retail/observations/{Samples.Id}/replacement", Samples.Observation());
		var cut = Render<Observations>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("5400000000000", StringComparison.Ordinal));
		await Button(cut, "Replace price of 5400000000000").ClickAsync(new());
		await cut.Find("form:not([role=search])").SubmitAsync();
		await cut.WaitForAssertionAsync(() => Assert.Contains(Api.Calls, call => string.Equals(call.Method, "POST", StringComparison.Ordinal)));
		var sent = Api.Calls.Single(call => string.Equals(call.Method, "POST", StringComparison.Ordinal));
		Assert.Equal($"api/v1/admin/retail/observations/{Samples.Id}/replacement", sent.Path);
		Assert.Contains("\"priceEur\":2.49", sent.Body, StringComparison.Ordinal);
		Assert.Contains("2026-12-29T10:00:00", sent.Body, StringComparison.Ordinal);
		Assert.Contains("\"priceZone\":\"Z1\"", sent.Body, StringComparison.Ordinal);
	}

	/// <summary>
	/// Choosing a state reads the first page of that state.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Filter_ByState_AsksTheApiForThatState()
	{
		Api.Answer("GET api/v1/admin/retail/observations", Samples.Page(Samples.Observation()));
		var cut = Render<Observations>();

		await cut.Find("#StatusFilter").ChangeAsync(new() { Value = "Quarantined" });

		await cut.WaitForAssertionAsync(() => Assert.Contains(Api.Calls, call => call.Path.Contains("status=Quarantined&page=1", StringComparison.Ordinal)));
	}
	#endregion
}
