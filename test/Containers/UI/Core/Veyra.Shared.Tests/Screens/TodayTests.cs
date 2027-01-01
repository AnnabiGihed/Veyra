namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Offline;
using Veyra.ViewModels.Sessions;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the states of the Today screen.
/// </summary>
public sealed class TodayTests : AppContext
{
	#region Static Instances
	/// <summary>
	/// A day with one routine task.
	/// </summary>
	private static readonly TodayView Day = new(
		new DateOnly(2026, 12, 29),
		null,
		null,
		new TodayRoutines([new OccurrenceView(Guid.NewGuid(), new DateOnly(2026, 12, 29), Guid.NewGuid(), "Shower", DateTimeOffset.UnixEpoch, 10, DayPart.Morning, true, null)], null),
		null,
		null,
		null,
		null,
		null,
		null);
	#endregion

	#region State Tests
	/// <summary>
	/// Verifies that the screen says it is loading while the server has not answered.
	/// </summary>
	[Fact]
	public void Today_NoAnswerYet_ShowsLoading()
	{
		UseFakes();
		Api.IsSilent = true;
		var screen = Render<Today>();
		Assert.Contains("Loading", screen.Markup, StringComparison.Ordinal);
	}

	/// <summary>
	/// Verifies the empty state when no feature is on.
	/// </summary>
	[Fact]
	public void Today_NoSection_ShowsEmpty()
	{
		UseFakes();
		Api.Answers[typeof(TodayView)] = Day with { Routines = null };
		var screen = Render<Today>();
		screen.WaitForAssertion(() => Assert.Contains("Nothing is switched on yet.", screen.Markup, StringComparison.Ordinal));
	}

	/// <summary>
	/// Verifies the failure state without a cached copy.
	/// </summary>
	[Fact]
	public void Today_UnreachableWithoutCache_ShowsError()
	{
		UseFakes();
		Api.Failure = ApiError.Unreachable();
		var screen = Render<Today>();
		screen.WaitForAssertion(() => Assert.Contains("Try again", screen.Markup, StringComparison.Ordinal));
		Assert.NotEmpty(screen.FindAll("[role=alert]"));
	}

	/// <summary>
	/// Verifies that the cached day is shown, marked as a copy, when the server does not answer.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Today_UnreachableWithCache_ShowsSavedCopy()
	{
		UseFakes();
		await Services.GetRequiredService<IReadCache>().WriteAsync(Endpoints.Today().Path, Day, default);
		Api.Failure = ApiError.Unreachable();
		var screen = Render<Today>();
		await screen.WaitForAssertionAsync(() => Assert.Contains("saved copy", screen.Markup, StringComparison.Ordinal));
		await screen.WaitForAssertionAsync(() => Assert.Contains("Shower", screen.Markup, StringComparison.Ordinal));
	}

	/// <summary>
	/// Verifies that a check-off without a connection is shown as pending.
	/// </summary>
	[Fact]
	public void Today_CheckOffOffline_ShowsPending()
	{
		UseFakes();
		Api.Answers[typeof(TodayView)] = Day;
		var screen = Render<Today>();
		screen.WaitForElement("button.vy-check");
		Api.Failure = ApiError.Unreachable();
		screen.Find("button.vy-check").Click();
		screen.WaitForAssertion(() => Assert.Contains("Pending", screen.Markup, StringComparison.Ordinal));
	}
	#endregion

	#region Demo Tests
	/// <summary>
	/// Verifies that the demo shows fictional content without calls, prompts or registrations.
	/// </summary>
	[Fact]
	public void Today_Demo_IsOfflineAndReadOnly()
	{
		Services.AddSingleton<ISessionManager>(Sessions);
		Sessions.State = SessionState.Demo;
		var screen = Render<Today>();
		screen.WaitForElement("button.vy-check");
		Assert.True(screen.Find("button.vy-check").HasAttribute("disabled"));
		Assert.NotEmpty(screen.FindAll(".vy-meals"));
		Assert.NotEmpty(screen.FindAll(".vy-shopping"));
		Assert.Equal(0, Phone.Intrusions);
		Assert.Empty(Directory.GetFiles(Folder));
	}

	/// <summary>
	/// Verifies that the demo refuses every change.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task DemoApiClient_Change_IsRefused()
	{
		Services.AddSingleton<ISessionManager>(Sessions);
		Sessions.State = SessionState.Demo;
		var result = await Services.GetRequiredService<IApiClient>().SendAsync(Endpoints.ProposePlan(), default);
		Assert.Equal(ApiError.DemoCode, result.Error?.Code);
	}
	#endregion

	#region Registration Tests
	/// <summary>
	/// Verifies that the registrations resolve without a cycle and share the account-bound services.
	/// </summary>
	[Fact]
	public void AddVeyraApp_WithAdapters_Resolves()
	{
		Assert.IsType<SessionManager>(Services.GetRequiredService<ISessionManager>());
		Assert.Equal(5, Services.GetServices<ISessionBoundData>().Count());
		Assert.Same(Services.GetRequiredService<IOfflineOutbox>(), Services.GetServices<ISessionBoundData>().First());
	}
	#endregion
}
