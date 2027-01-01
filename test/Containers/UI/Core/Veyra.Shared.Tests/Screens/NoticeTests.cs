namespace Veyra.Shared.Tests.Screens;

using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Veyra.Shared.Components;
using Veyra.Shared.Screens;
using Veyra.ViewModels.Alarms;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Localization;
using Veyra.ViewModels.Platform;
using Veyra.ViewModels.Sessions;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Checks the alarm notices, the cleanup notice, unknown values and the hidden token.
/// </summary>
public sealed class NoticeTests : AppContext
{
	#region Tests
	/// <summary>
	/// Missed alarms show their wake time, and only the wanted warnings show.
	/// </summary>
	[Fact]
	public void AlarmNotices_MissedAndProblems_AreShown()
	{
		UseFakes();
		var rang = new DateTimeOffset(2026, 12, 28, 5, 30, 0, TimeSpan.Zero);
		var report = new AlarmReport([], [AlarmWarning.RestoreRequired, AlarmWarning.UpdateRequired, AlarmWarning.NoFullScreen], new AlarmPermissions(true, true, true), null, true)
		{
			Missed = [new MissedAlarm(Guid.NewGuid(), rang, new TimeOnly(6, 30), "Europe/Brussels", true)],
		};

		var notices = Render<AlarmNotices>(parameters => parameters
			.Add(component => component.Report, report)
			.Add(component => component.Only, [AlarmWarning.RestoreRequired, AlarmWarning.UpdateRequired]));

		Assert.Contains("Missed alarm", notices.Markup, StringComparison.Ordinal);
		Assert.Contains("06:30", notices.Markup, StringComparison.Ordinal);
		Assert.Contains("must be restored", notices.Markup, StringComparison.Ordinal);
		Assert.Contains("Update the app", notices.Markup, StringComparison.Ordinal);
		Assert.Equal(2, notices.FindAll("div.vy-alarm-warning").Count);
	}

	/// <summary>
	/// A value added by a newer server reads as unknown in every language.
	/// </summary>
	/// <param name="language">The language the fallback text is expected in.</param>
	/// <param name="expected">A part of the label.</param>
	[Theory]
	[InlineData(AppLanguage.English, "Unknown")]
	[InlineData(AppLanguage.French, "Inconnu")]
	[InlineData(AppLanguage.Dutch, "Onbekend")]
	public void Name_UnknownValue_FallsBack(AppLanguage language, string expected)
	{
		UseFakes();
		var words = Services.GetRequiredService<ILocalizer>();
		words.Use(language);

		Assert.StartsWith(expected, words.Name((MealKind)(-1)), StringComparison.Ordinal);
	}

	/// <summary>
	/// Data that could not be removed is said before anything else, also when nobody is signed in.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task VeyraApp_CleanupPending_SaysSo()
	{
		UseFakes();
		Sessions.State = SessionState.SignedOut;
		Sessions.IsCleanupPending = true;

		var app = Render<VeyraApp>();

		var notice = await app.WaitForElementAsync("p.vy-cleanup");

		Assert.Contains("previous account", notice.TextContent, StringComparison.Ordinal);
	}

	/// <summary>
	/// An answer about the alarms that this version cannot read is said on Today.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task Today_UnreadableAlarms_AsksToUpdate()
	{
		UseFakes();
		Api.Failure = new ApiError(200, ApiError.UnreadableCode, "Unreadable.");

		var today = Render<Today>();

		await today.WaitForAssertionAsync(() => Assert.Contains("Update the app. It cannot", today.Markup, StringComparison.Ordinal));
	}

	/// <summary>
	/// A sign-in request never prints its token.
	/// </summary>
	[Fact]
	public void CreateSessionRequest_ToString_HidesToken()
	{
		var text = new CreateSessionRequest("secret-token").ToString();

		Assert.DoesNotContain("secret", text, StringComparison.Ordinal);
	}
	#endregion
}
