namespace Veyra.Web.Tests.Features.Shared;

using Bunit;
using Veyra.Web.Features.Audit;
using Veyra.Web.Features.Dashboard;
using Veyra.Web.Features.Retail;
using Veyra.Web.Features.Shared.Api.Contracts;
using Veyra.Web.Tests.Infrastructure;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies that every page shows days and times in the one Belgian notation, with UTC next to a time.
/// </summary>
public sealed class DateNotationTests : PageTest
{
	#region Constants
	/// <summary>
	/// The written form of the moment of the samples.
	/// </summary>
	private const string Moment = "29/12/2026 10:00 UTC";
	#endregion

	#region Notation Tests
	/// <summary>
	/// The observations show when a price was seen.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Observations_ShowTheMoment()
	{
		Api.Answer("GET api/v1/admin/retail/observations", Samples.Page(Samples.Observation()));

		var cut = Render<Observations>();

		await cut.WaitForAssertionAsync(() => Assert.Contains(Moment, cut.Markup, StringComparison.Ordinal));
	}

	/// <summary>
	/// The import runs show when they started.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task ImportRuns_ShowTheMoment()
	{
		Api.Answer("GET api/v1/admin/retail/imports", Samples.Page(Samples.Run(ImportState.Succeeded)));

		var cut = Render<ImportRuns>();

		await cut.WaitForAssertionAsync(() => Assert.Contains(Moment, cut.Markup, StringComparison.Ordinal));
	}

	/// <summary>
	/// The audit log shows when an action happened.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task AuditLog_ShowsTheMoment()
	{
		Api.Answer("GET api/v1/admin/audit", Samples.Page(Samples.Audit()));

		var cut = Render<AuditLog>();

		await cut.WaitForAssertionAsync(() => Assert.Contains(Moment, cut.Markup, StringComparison.Ordinal));
	}

	/// <summary>
	/// The overview shows when the last good import ended.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Overview_ShowsTheMoment()
	{
		Api.Answer("GET api/v1/admin/retail/imports", Samples.Page(Samples.Run(ImportState.Succeeded)));

		var cut = Render<Overview>();

		await cut.WaitForAssertionAsync(() => Assert.Contains(Moment, cut.Markup, StringComparison.Ordinal));
	}

	/// <summary>
	/// The price sources show the day a grant expires.
	/// </summary>
	/// <returns>A task that completes with the test.</returns>
	[Fact]
	public async Task Sources_ShowTheDay()
	{
		Api.Answer("GET api/v1/admin/retail/sources", Samples.Page(Samples.Source() with { ExpiresOn = new DateOnly(2027, 3, 4) }));

		var cut = Render<Sources>();

		await cut.WaitForAssertionAsync(() => Assert.Contains("04/03/2027", cut.Markup, StringComparison.Ordinal));
	}
	#endregion
}
