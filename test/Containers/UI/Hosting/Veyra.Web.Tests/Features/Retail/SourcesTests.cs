namespace Veyra.Web.Tests.Features.Retail;

using Bunit;
using Veyra.Web.Features.Retail;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the grant form of price sources against a fake API.
/// </summary>
public sealed class SourcesTests : PageTest
{
	#region Form Tests
	/// <summary>
	/// A decision is sent for the named source with the version it was read at.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Save_OfADecision_SendsItWithTheVersion()
	{
		Api.Answer("GET api/v1/admin/retail/sources", Samples.Page(Samples.Source()));
		Api.Answer("PUT api/v1/admin/retail/sources/open-prices", Samples.Source());
		var cut = Render<Sources>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("open-prices", StringComparison.Ordinal));
		await Button(cut, "Record decision for open-prices").ClickAsync(new());
		await cut.Find("#EvidenceReference").ChangeAsync(new() { Value = "file-7" });
		AssertLabelsAreBound(cut);
		await cut.Find("form:not([role=search])").SubmitAsync();
		await cut.WaitForAssertionAsync(() => Assert.Contains(Api.Calls, call => string.Equals(call.Method, "PUT", StringComparison.Ordinal)));
		var sent = Api.Calls.Single(call => string.Equals(call.Method, "PUT", StringComparison.Ordinal));
		Assert.Equal($"api/v1/admin/retail/sources/open-prices", sent.Path);
		Assert.Contains("file-7", sent.Body, StringComparison.Ordinal);
		Assert.Contains("\"expectedVersion\":1", sent.Body, StringComparison.Ordinal);
	}

	/// <summary>
	/// A refused decision shows the reason of the API and keeps the form.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Save_WhenTheApiRefuses_KeepsTheForm()
	{
		Api.Answer("GET api/v1/admin/retail/sources", Samples.Page(Samples.Source()));
		Refuse("PUT api/v1/admin/retail/sources/open-prices", "Retail.Source.EvidenceRequired", "Name the evidence.");
		var cut = Render<Sources>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("open-prices", StringComparison.Ordinal));
		await Button(cut, "Record decision for open-prices").ClickAsync(new());
		await cut.Find("form:not([role=search])").SubmitAsync();

		await cut.WaitForAssertionAsync(() => Assert.Contains("Name the evidence.", cut.Markup, StringComparison.Ordinal));
		Assert.NotEmpty(cut.FindAll("#EvidenceReference"));
	}

	/// <summary>
	/// A terms address that is not a web address keeps the form open and sends nothing.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Save_WithAWrongAddress_ShowsValidationAndSendsNothing()
	{
		Api.Answer("GET api/v1/admin/retail/sources", Samples.Page(Samples.Source()));
		var cut = Render<Sources>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("open-prices", StringComparison.Ordinal));
		await Button(cut, "Record decision for open-prices").ClickAsync(new());
		await cut.Find("#TermsUrl").ChangeAsync(new() { Value = "terms page" });

		await cut.Find("form:not([role=search])").SubmitAsync();

		await cut.WaitForAssertionAsync(() => Assert.Contains("Write a full address", cut.Markup, StringComparison.Ordinal));
		Assert.DoesNotContain(Api.Calls, call => !string.Equals(call.Method, "GET", StringComparison.Ordinal));
	}
	#endregion
}
