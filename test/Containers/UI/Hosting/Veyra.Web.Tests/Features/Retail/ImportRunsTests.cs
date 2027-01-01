namespace Veyra.Web.Tests.Features.Retail;

using Bunit;
using Veyra.Web.Features.Retail;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the retry of failed imports against a fake API.
/// </summary>
public sealed class ImportRunsTests : PageTest
{
	#region Retry Tests
	/// <summary>
	/// A failed run can be asked to run again, after which the list is read again.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Retry_OfAFailedRun_PostsAndReloads()
	{
		Api.Answer("GET api/v1/admin/retail/imports", Samples.Page(Samples.Run(ImportState.Failed)));
		Api.Answer($"POST api/v1/admin/retail/imports/{Samples.Id}/retry", Samples.Run(ImportState.Running));
		var cut = Render<ImportRuns>();
		await cut.WaitForStateAsync(() => cut.Markup.Contains("Retail.Import.Unreachable", StringComparison.Ordinal));
		var reads = Api.Calls.Count;

		await Button(cut, "Retry open-prices be").ClickAsync(new());

		await cut.WaitForAssertionAsync(() => Assert.True(Api.Calls.Count > reads + 1));
		Assert.Contains(Api.Calls, call => call.Path.EndsWith("/retry", StringComparison.Ordinal));
	}
	#endregion
}
