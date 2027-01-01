namespace Veyra.Web.Tests.Features.Retail;

using Bunit;
using Veyra.Web.Features.Retail;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the store form against a fake API.
/// </summary>
public sealed class StoresTests : PageTest
{
	#region Form Tests
	/// <summary>
	/// A time that is not hours and minutes keeps the form open.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Save_WithAWrongTime_ShowsValidationAndSendsNothing()
	{
		Api.Answer("GET api/v1/admin/retail/stores", Samples.Page(Samples.Store()));
		Api.Answer($"PUT api/v1/admin/retail/stores/{Samples.Id}", Samples.Store());
		var cut = Render<Stores>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("Colruyt Gent", StringComparison.Ordinal));
		await Button(cut, "Edit Colruyt Gent").ClickAsync(new());
		await cut.Find("#Hours0Opens").ChangeAsync(new() { Value = "9 o'clock" });
		await cut.Find("form:not([role=search])").SubmitAsync();
		await cut.WaitForAssertionAsync(() => Assert.Contains("Write a time as HH:mm.", cut.Markup, StringComparison.Ordinal));
		Assert.DoesNotContain(Api.Calls, call => !string.Equals(call.Method, "GET", StringComparison.Ordinal));
		AssertLabelsAreBound(cut);
	}

	/// <summary>
	/// A changed store is sent with its hours and version.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Save_OfAChange_SendsTheHoursAndVersion()
	{
		Api.Answer("GET api/v1/admin/retail/stores", Samples.Page(Samples.Store()));
		Api.Answer($"PUT api/v1/admin/retail/stores/{Samples.Id}", Samples.Store());
		var cut = Render<Stores>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("Colruyt Gent", StringComparison.Ordinal));
		await Button(cut, "Edit Colruyt Gent").ClickAsync(new());
		await cut.Find("form:not([role=search])").SubmitAsync();
		await cut.WaitForAssertionAsync(() => Assert.Contains(Api.Calls, call => string.Equals(call.Method, "PUT", StringComparison.Ordinal)));
		var sent = Api.Calls.Single(call => string.Equals(call.Method, "PUT", StringComparison.Ordinal));
		Assert.Equal($"api/v1/admin/retail/stores/{Samples.Id}", sent.Path);
		Assert.Contains("\"expectedVersion\":5", sent.Body, StringComparison.Ordinal);
		Assert.Contains("09:00", sent.Body, StringComparison.Ordinal);
		Assert.Contains("Colruyt Gent", sent.Body, StringComparison.Ordinal);
	}
	#endregion
}
