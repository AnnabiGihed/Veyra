namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Components;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Storage;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies the profile screen, the name in the guided setup and the greeting on Today.
/// </summary>
public sealed class ProfileTests : AppContext
{
	#region Static Instances
	/// <summary>
	/// An account whose person gave a name.
	/// </summary>
	private static readonly AccountProfile Named = new(Guid.NewGuid(), AppLanguage.English, "Europe/Brussels", DateTimeOffset.UnixEpoch, 1, "Kim");

	/// <summary>
	/// A health profile of an adult.
	/// </summary>
	private static readonly HealthProfileView Body = new(new DateOnly(1990, 1, 1), FormulaReference.Unspecified, 170, ActivityLevel.Light, null, [], 1);
	#endregion

	#region Profile Screen Tests
	/// <summary>
	/// Verifies that a new name is sent, confirmed and kept for the greeting without a connection.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Profile_NewName_IsSentAndKeptOnThePhone()
	{
		UseFakes();
		Api.Answers[typeof(AccountProfile)] = Named with { Name = null };
		var screen = Render<Profile>();
		await (await screen.WaitForElementAsync("input.vy-name")).ChangeAsync(" Kim ");
		Api.Answers[typeof(AccountProfile)] = Named;

		await screen.Find("button.vy-save-name").ClickAsync(new());

		await screen.WaitForAssertionAsync(() => Assert.Contains("Your profile is saved.", screen.Markup, StringComparison.Ordinal));
		Assert.Equal("Kim", Assert.Single(Api.Bodies.OfType<ChangeNameRequest>()).Name);
		var kept = await Services.GetRequiredService<IReadCache>().ReadAsync<AccountProfile>(Endpoints.Account().Path, default);
		Assert.Equal("Kim", kept?.Name);
	}

	/// <summary>
	/// Verifies that the basic information and a typed weight are saved together.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Profile_BodyAndWeight_AreSaved()
	{
		UseFakes();
		Api.Answers[typeof(AccountProfile)] = Named;
		Api.Answers[typeof(HealthProfileView)] = Body;
		Api.Answers[typeof(WeightView)] = new WeightView(Guid.NewGuid(), new DateOnly(2026, 12, 29), 70, MeasurementSource.Manual, null);
		var screen = Render<Profile>();
		await (await screen.WaitForElementAsync(".vy-profile-body input.vy-new-weight")).ChangeAsync("70");

		await screen.Find("button.vy-save-body").ClickAsync(new());

		await screen.WaitForAssertionAsync(() => Assert.Contains("saved", screen.Find("p.vy-body-message").TextContent, StringComparison.Ordinal));
		Assert.Equal(170, Assert.Single(Api.Bodies.OfType<SaveHealthProfileRequest>()).HeightCm);
		Assert.Equal(70, Assert.Single(Api.Bodies.OfType<LogWeightRequest>()).WeightKg);
	}

	/// <summary>
	/// Verifies that a refused profile shows the reason and logs no weight.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task ProfileBody_ProfileRefused_LogsNoWeight()
	{
		UseFakes();
		Api.Answers[typeof(HealthProfileView)] = Body;
		var body = Render<ProfileBody>();
		await (await body.WaitForElementAsync("input.vy-new-weight")).ChangeAsync("70");
		Api.ChangeFailure = new ApiError(400, "Health.Profile.Invalid", "Refused.");

		await body.Find("button.vy-save-body").ClickAsync(new());

		await body.WaitForAssertionAsync(() => Assert.Equal("alert", body.Find("p.vy-body-message").GetAttribute("role")));
		Assert.Single(Api.Bodies.OfType<SaveHealthProfileRequest>());
		Assert.Empty(Api.Bodies.OfType<LogWeightRequest>());
	}

	/// <summary>
	/// Verifies that the body data of a switched-off health profile is not asked for and that the person learns why.
	/// </summary>
	[Fact]
	public void ProfileBody_HealthOff_SaysWhereToSwitchItOn()
	{
		UseFakes();
		Api.Failure = new ApiError(403, ApiError.FeatureDisabledCode, "Off.");
		var body = Render<ProfileBody>();
		body.WaitForAssertion(() => Assert.Contains("which is switched off", body.Markup, StringComparison.Ordinal));
		Assert.Empty(body.FindAll("input"));
	}
	#endregion

	#region Setup Tests
	/// <summary>
	/// Verifies that the setup saves the name before it goes on, and stays when the server refuses it.
	/// </summary>
	/// <param name="isRefused">Whether the server refuses the name.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task SetupFeatures_NameTyped_GoesOnOnlyWhenSaved(bool isRefused)
	{
		UseFakes();
		Api.Answers[typeof(PrivacyOverview)] = new PrivacyOverview([], [], 1);
		Api.Answers[typeof(AccountProfile)] = Named;
		Api.ChangeFailure = isRefused ? new ApiError(400, "Account.Name.Invalid", "Refused.") : null;
		var isDone = false;
		var step = Render<SetupFeatures>(parameters => parameters.Add(part => part.OnDone, EventCallback.Factory.Create(this, () => isDone = true)));
		await (await step.WaitForElementAsync("input.vy-name")).ChangeAsync("Robin");

		await step.Find("button.vy-next").ClickAsync(new());

		await step.WaitForAssertionAsync(() => Assert.Equal(!isRefused, isDone));
		Assert.Equal("Robin", Assert.Single(Api.Bodies.OfType<ChangeNameRequest>()).Name);
		Assert.Equal(isRefused, step.Markup.Contains("The name is too long", StringComparison.Ordinal));
	}
	#endregion

	#region Double Click Tests
	/// <summary>
	/// Verifies that the setup step takes no second click while the name is being saved.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SetupFeatures_ClickedTwiceWhileSaving_SavesOnce()
	{
		UseFakes();
		Api.Answers[typeof(PrivacyOverview)] = new PrivacyOverview([], [], 1);
		Api.Answers[typeof(AccountProfile)] = Named;
		var step = Render<SetupFeatures>();
		await (await step.WaitForElementAsync("input.vy-name")).ChangeAsync("Robin");
		Api.IsSilent = true;

		_ = step.Find("button.vy-next").ClickAsync(new());
		await step.WaitForAssertionAsync(() => Assert.True(step.Find("button.vy-next").HasAttribute("disabled")));
		_ = step.Find("button.vy-next").ClickAsync(new());

		Assert.Single(Api.Bodies.OfType<ChangeNameRequest>());
	}
	#endregion

	#region Greeting Tests
	/// <summary>
	/// Verifies that Today greets the person by name.
	/// </summary>
	[Fact]
	public void Today_NameGiven_GreetsThePerson()
	{
		UseFakes();
		Api.Answers[typeof(AccountProfile)] = Named;
		Api.Answers[typeof(TodayView)] = new TodayView(new DateOnly(2026, 12, 29), null, null, null, null, null, null, null, null, null);
		var screen = Render<Today>();
		screen.WaitForAssertion(() => Assert.Equal("Hello, Kim", screen.Find("h1").TextContent));
	}
	#endregion
}
