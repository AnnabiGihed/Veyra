namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Veyra.Shared.Components;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Drafts;
using Veyra.ViewModels.Screens;
using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Checks going to sleep and waking up with one tap each, at any hour.
/// </summary>
public sealed class NightTests : AppContext
{
	#region Static Instances
	/// <summary>
	/// An early evening in Brussels: 19:00 local time.
	/// </summary>
	private static readonly DateTimeOffset Evening = new(2026, 12, 29, 18, 0, 0, TimeSpan.Zero);
	#endregion

	#region Fields
	/// <summary>
	/// The clock of the phone.
	/// </summary>
	private readonly FakeTimeProvider clock = new(Evening);
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="NightTests"/> class in the early evening.
	/// </summary>
	public NightTests()
	{
		Services.AddSingleton<TimeProvider>(clock);
		UseFakes();
	}
	#endregion

	#region Tests
	/// <summary>
	/// A night that began early is saved with both times when the person wakes up.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task WakeUp_EarlyNight_IsSaved()
	{
		var card = Render<NightCard>();
		await ClickAsync(card, "button.vy-go-to-sleep");
		await card.WaitForAssertionAsync(() => Assert.Contains("In bed since 19:00", card.Markup, StringComparison.Ordinal));
		clock.Advance(TimeSpan.FromHours(8));
		await ClickAsync(card, ".vy-preset:nth-child(4)");
		await ClickAsync(card, "button.vy-awake");

		await card.WaitForAssertionAsync(() => Assert.Contains("Your night is saved", card.Markup, StringComparison.Ordinal));
		var body = Assert.IsType<System.Text.Json.JsonElement>(Assert.Single(Api.Bodies));
		Assert.Equal(Evening, body.GetProperty("bedAtUtc").GetDateTimeOffset());
		Assert.Equal(Evening.AddHours(8), body.GetProperty("wokeAtUtc").GetDateTimeOffset());
		Assert.Equal(4, body.GetProperty("quality").GetInt32());
		Assert.NotEmpty(card.FindAll("button.vy-go-to-sleep"));
	}

	/// <summary>
	/// A night the server would refuse is explained and stays open.
	/// </summary>
	/// <param name="minutes">The time in bed.</param>
	/// <param name="text">What the person reads.</param>
	/// <returns>A task that completes when the check is done.</returns>
	[Theory]
	[InlineData(29, "less than 30 minutes")]
	[InlineData(1081, "more than 18 hours")]
	public async Task WakeUp_RefusedLength_Explains(int minutes, string text)
	{
		var card = Render<NightCard>();
		await ClickAsync(card, "button.vy-go-to-sleep");
		await card.WaitForElementAsync("button.vy-awake");
		clock.Advance(TimeSpan.FromMinutes(minutes));
		await ClickAsync(card, "button.vy-awake");
		await card.WaitForAssertionAsync(() => Assert.Contains(text, card.Markup, StringComparison.Ordinal));
		Assert.Empty(Api.Bodies);
		Assert.NotEmpty(card.FindAll("button.vy-awake"));
	}

	/// <summary>
	/// A forgotten end is filled in with the time on the clock.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task WakeUpEarlier_NextDay_UsesTypedTime()
	{
		var card = Render<NightCard>();
		await ClickAsync(card, "button.vy-go-to-sleep");
		await card.WaitForElementAsync("button.vy-awake");
		clock.Advance(TimeSpan.FromHours(20));
		await card.InvokeAsync(() => card.Find("input.vy-woke-at").ChangeAsync("05:30:00"));
		await ClickAsync(card, "button.vy-awake-earlier");
		await card.WaitForAssertionAsync(() => Assert.Single(Api.Bodies));
		Assert.Equal(new DateTimeOffset(2026, 12, 30, 4, 30, 0, TimeSpan.Zero), ((System.Text.Json.JsonElement)Api.Bodies[0]).GetProperty("wokeAtUtc").GetDateTimeOffset());
	}

	/// <summary>
	/// A morning that already has a typed night is not saved twice.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task WakeUp_NightAlreadyTyped_Explains()
	{
		IReadOnlyList<SleepLogView> logs = [new(Guid.NewGuid(), new DateOnly(2026, 12, 30), Evening, Evening.AddHours(8), SleepSource.Manual, null, null, 480)];
		Api.Answers[typeof(IReadOnlyList<SleepLogView>)] = logs;
		var card = Render<NightCard>();
		await ClickAsync(card, "button.vy-go-to-sleep");
		await card.WaitForElementAsync("button.vy-awake");
		clock.Advance(TimeSpan.FromHours(8));
		await ClickAsync(card, "button.vy-awake");
		await card.WaitForAssertionAsync(() => Assert.Contains("already added a night", card.Markup, StringComparison.Ordinal));
		Assert.Empty(Api.Bodies);
	}

	/// <summary>
	/// The silence ends at the next alarm when that rings within twelve hours.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GoToSleep_AlarmInTheMorning_EndsSilenceThere()
	{
		var ring = Evening.AddHours(9);
		Api.Answers[typeof(AlarmSchedule)] = new AlarmSchedule(1, [new AlarmView(Guid.NewGuid(), new DateOnly(2026, 12, 30), new TimeOnly(4, 0), "Europe/Brussels", ring, ClockChange.None)]);
		await Services.GetRequiredService<IAlarmCoordinator>().SynchronizeAsync(default);
		var card = Render<NightCard>();
		await ClickAsync(card, "button.vy-go-to-sleep");
		await card.WaitForAssertionAsync(() => Assert.Contains("silent until 04:00", card.Markup, StringComparison.Ordinal));
		Assert.Equal(ring, (await Services.GetRequiredService<IDraftStore>().ReadAsync(default)).Night?.QuietUntilUtc);
	}

	/// <summary>
	/// Alarms that are read after bedtime still end the silence.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task GoToSleep_AlarmsReadLater_ShortensSilence()
	{
		var ring = Evening.AddHours(9);
		Api.Answers[typeof(AlarmSchedule)] = new AlarmSchedule(1, [new AlarmView(Guid.NewGuid(), new DateOnly(2026, 12, 30), new TimeOnly(4, 0), "Europe/Brussels", ring, ClockChange.None)]);
		var alarms = Services.GetRequiredService<IAlarmCoordinator>();
		await alarms.SynchronizeAsync(default);
		Sessions.State = SessionState.Ended;
		await alarms.RestoreAsync(default);
		Assert.Null(alarms.Latest);
		Sessions.State = SessionState.SignedIn;
		await Services.GetRequiredService<NightViewModel>().GoToSleepAsync(default);
		Assert.Equal(ring, (await Services.GetRequiredService<IDraftStore>().ReadAsync(default)).Night?.QuietUntilUtc);
	}

	/// <summary>
	/// A night that did not fit in the queue is sent later with its first wake-up time and quality.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task WakeUp_AfterRefusal_KeepsFirstEnd()
	{
		var night = new StartedNight(Guid.NewGuid(), Evening, Evening.AddHours(9));
		var end = Evening.AddHours(8);
		await Services.GetRequiredService<IDraftStore>().UpdateAsync(
			state => state with { Night = night with { Finished = new LogSleepRequest(Evening, end, SleepSource.Manual, null, 2, night.OperationId, end) } }, default);
		clock.Advance(TimeSpan.FromHours(10));
		await ClickAsync(Render<NightCard>(), "button.vy-awake");
		var body = (System.Text.Json.JsonElement)Assert.Single(Api.Bodies);
		Assert.Equal((end, 2), (body.GetProperty("wokeAtUtc").GetDateTimeOffset(), body.GetProperty("quality").GetInt32()));
	}

	/// <summary>
	/// Switching sleep off forgets the night, because nothing would show it any more.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SetFeature_SleepOff_ForgetsNight()
	{
		var card = Render<NightCard>();
		await ClickAsync(card, "button.vy-go-to-sleep");
		await card.WaitForElementAsync("button.vy-awake");
		Api.Answers[typeof(PrivacyOverview)] = new PrivacyOverview([new FeatureState(VeyraFeature.Sleep, false, null)], [], 2);
		await Services.GetRequiredService<PrivacyViewModel>().SetFeatureAsync(VeyraFeature.Sleep, isOn: false, default);
		Assert.Null((await Services.GetRequiredService<IDraftStore>().ReadAsync(default)).Night);
	}

	/// <summary>
	/// The question before signing out says that the open night is lost.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SignOut_OpenNight_Warns()
	{
		var card = Render<NightCard>();
		await ClickAsync(card, "button.vy-go-to-sleep");
		await card.WaitForElementAsync("button.vy-awake");
		var settings = Render<Settings>();
		await (await settings.WaitForElementAsync("button.vy-sign-out")).ClickAsync(new MouseEventArgs());
		var warning = await settings.WaitForElementAsync(".vy-draft");
		Assert.Contains("will be lost", warning.TextContent, StringComparison.Ordinal);
	}

	/// <summary>
	/// A night that was forgotten for more than a day still ends at the first such time after bedtime.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task WakeUpEarlier_TwoDaysLater_UsesFirstMorning()
	{
		var card = Render<NightCard>();
		await ClickAsync(card, "button.vy-go-to-sleep");
		await card.WaitForElementAsync("button.vy-awake");
		clock.Advance(TimeSpan.FromHours(40));
		await card.InvokeAsync(() => card.Find("input.vy-woke-at").ChangeAsync("05:30:00"));
		await ClickAsync(card, "button.vy-awake-earlier");
		await card.WaitForAssertionAsync(() => Assert.Contains("Your night is saved", card.Markup, StringComparison.Ordinal));
		Assert.Equal(new DateTimeOffset(2026, 12, 30, 4, 30, 0, TimeSpan.Zero), ((System.Text.Json.JsonElement)Api.Bodies[0]).GetProperty("wokeAtUtc").GetDateTimeOffset());
	}

	/// <summary>
	/// A time that has not come yet is refused.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task WakeUpEarlier_TimeStillToCome_Explains()
	{
		var card = Render<NightCard>();
		await ClickAsync(card, "button.vy-go-to-sleep");
		await card.WaitForElementAsync("button.vy-awake");
		clock.Advance(TimeSpan.FromHours(8));
		await card.InvokeAsync(() => card.Find("input.vy-woke-at").ChangeAsync("05:30:00"));
		await ClickAsync(card, "button.vy-awake-earlier");
		await card.WaitForAssertionAsync(() => Assert.Contains("has not come yet", card.Markup, StringComparison.Ordinal));
		Assert.Empty(Api.Bodies);
	}

	/// <summary>
	/// Staying up forgets the night.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task StayUp_StartedNight_IsForgotten()
	{
		var card = Render<NightCard>();
		await ClickAsync(card, "button.vy-go-to-sleep");
		await ClickAsync(card, "button.vy-stay-up");
		await card.WaitForElementAsync("button.vy-go-to-sleep");
		Assert.Null((await Services.GetRequiredService<IDraftStore>().ReadAsync(default)).Night);
	}

	/// <summary>
	/// The example account has no night to record.
	/// </summary>
	[Fact]
	public void Card_Demo_IsHidden()
	{
		Sessions.State = SessionState.Demo;
		Assert.Empty(Render<NightCard>().Markup.Trim());
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Waits for an element and clicks it.
	/// </summary>
	/// <param name="card">The card.</param>
	/// <param name="selector">Finds the element.</param>
	/// <returns>A task that completes when the check is done.</returns>
	private static async Task ClickAsync(IRenderedComponent<NightCard> card, string selector)
	{
		await card.WaitForElementAsync(selector).ConfigureAwait(false);
		await card.InvokeAsync(() => card.Find(selector).ClickAsync(new MouseEventArgs())).ConfigureAwait(false);
	}
	#endregion
}
