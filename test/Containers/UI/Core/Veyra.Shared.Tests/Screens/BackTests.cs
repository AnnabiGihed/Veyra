namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Screens;
using Veyra.Shared.Tests.Fakes;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks that Back closes what a screen opened on top of itself before it leaves the screen.
/// </summary>
public sealed class BackTests : AppContext
{
	#region Fields
	/// <summary>
	/// The phone's Back button.
	/// </summary>
	private readonly FakeBackButton back = new();
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="BackTests"/> class.
	/// </summary>
	public BackTests() => Services.AddSingleton<IBackButton>(back);
	#endregion

	#region Tests
	/// <summary>
	/// Back on the sign-in returns to the welcome.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Back_OnSignIn_ReturnsToWelcome()
	{
		UseFakes();
		Sessions.State = SessionState.SignedOut;
		var screen = Render<Welcome>();
		await screen.Find("button.vy-sign-in").ClickAsync(new MouseEventArgs());
		await screen.WaitForElementAsync("button.vy-google");

		await screen.InvokeAsync(back.Press);

		await screen.WaitForElementAsync("button.vy-sign-in");
		Assert.Equal(0, back.Answers);
	}

	/// <summary>
	/// Back on the question whether to sign out answers no.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Back_OnSignOutQuestion_Cancels()
	{
		UseFakes();
		var screen = Render<Settings>();
		await (await screen.WaitForElementAsync("button.vy-sign-out")).ClickAsync(new MouseEventArgs());
		await screen.WaitForElementAsync("[role=alertdialog]");

		await screen.InvokeAsync(back.Press);

		await screen.WaitForElementAsync("button.vy-sign-out");
		Assert.Equal(SessionState.SignedIn, Sessions.State);
		Assert.Equal(0, back.Answers);
	}

	/// <summary>
	/// Back on the review of a new sleep plan closes the review without confirming the plan.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Back_OnPlanReview_ClosesItWithoutConfirming()
	{
		UseFakes();
		var today = new DateOnly(2027, 1, 1);
		var now = new DateTimeOffset(2027, 1, 1, 9, 0, 0, TimeSpan.Zero);
		Api.Answers[typeof(ProposalView)] = new ProposalView(Guid.NewGuid(), 1, ProposalStatus.Open, today, "Europe/Brussels", now, now.AddDays(1), true, [], []);
		var screen = Render<Sleep>();
		await (await screen.WaitForElementAsync("button.vy-propose")).ClickAsync(new MouseEventArgs());
		await screen.WaitForElementAsync(".vy-proposal");

		await screen.InvokeAsync(back.Press);

		await screen.WaitForAssertionAsync(() => Assert.Empty(screen.FindAll(".vy-proposal")));
		Assert.DoesNotContain(Api.Calls, call => call.Contains("confirm", StringComparison.OrdinalIgnoreCase));
		Assert.Equal(0, back.Answers);
	}
	#endregion
}
