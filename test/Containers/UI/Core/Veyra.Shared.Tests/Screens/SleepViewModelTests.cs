namespace Veyra.Shared.Tests.Screens;

using Microsoft.Extensions.DependencyInjection;
using Veyra.ViewModels.Api;
using Veyra.ViewModels.Api.Contracts;
using Veyra.ViewModels.Screens;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 01-2027
/// Purpose     : Verifies that saving the sleep profile leads to a proposal, and which mornings the screen announces.
/// </summary>
public sealed class SleepViewModelTests : AppContext
{
	#region Constants
	/// <summary>
	/// The call that saves the profile.
	/// </summary>
	private const string SaveCall = "PUT sleep/profile";

	/// <summary>
	/// The call that asks for a plan to review.
	/// </summary>
	private const string ProposeCall = "POST schedule/proposals";
	#endregion

	#region Save Tests
	/// <summary>
	/// Verifies that a saved profile is followed by a proposal.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SaveProfileAsync_Saved_ProposesPlan()
	{
		var model = await LoadAsync();
		Fill(model.Form);
		Api.Answers[typeof(SleepProfileView)] = Saved(model.Form);

		await model.SaveProfileAsync(CancellationToken.None);

		Assert.Equal([SaveCall, ProposeCall], Api.Calls.Where(call => call is SaveCall or ProposeCall), StringComparer.Ordinal);
	}

	/// <summary>
	/// Verifies that a refused save asks for no proposal and keeps what was entered.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task SaveProfileAsync_Refused_ProposesNothingAndKeepsEntries()
	{
		var model = await LoadAsync();
		Fill(model.Form);
		Api.ChangeFailure = new ApiError(409, "Sleep.Profile.VersionMismatch", "Changed elsewhere.");

		await model.SaveProfileAsync(CancellationToken.None);

		Assert.Contains(SaveCall, Api.Calls, StringComparer.Ordinal);
		Assert.DoesNotContain(ProposeCall, Api.Calls, StringComparer.Ordinal);
		Assert.Equal(new TimeOnly(9, 0), model.Form.UsualStart);
		Assert.True(model.IsProblem);
	}
	#endregion

	#region Morning Tests
	/// <summary>
	/// Verifies that past mornings and days without an alarm are left out, and that the soonest three are shown.
	/// </summary>
	/// <returns>A task that completes when the check is done.</returns>
	[Fact]
	public async Task FindComingMornings_MixedDays_ReturnsSoonestThreeWithAlarm()
	{
		var today = new DateOnly(2026, 12, 29);
		Api.Answers[typeof(PlanView)] = new PlanView(
			1, DateTimeOffset.UnixEpoch, today, today.AddDays(5),
			[Morning(today.AddDays(4), true), Morning(today, true), Morning(today.AddDays(1), false), Morning(today.AddDays(3), true), Morning(today.AddDays(2), true), Morning(today.AddDays(5), true)],
			[], []);

		var model = await LoadAsync();

		Assert.Equal([today.AddDays(2), today.AddDays(3), today.AddDays(4)], model.FindComingMornings().Select(day => day.Date));
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Reads the sleep screen with the fakes.
	/// </summary>
	/// <returns>The view model after its first reading.</returns>
	private async Task<SleepViewModel> LoadAsync()
	{
		UseFakes();
		var model = Services.GetRequiredService<SleepViewModel>();
		await model.LoadAsync(CancellationToken.None).ConfigureAwait(false);
		return model;
	}

	/// <summary>
	/// Enters what a person has to tell before the profile can be saved.
	/// </summary>
	/// <param name="form">The form.</param>
	private static void Fill(SleepForm form)
	{
		form.UsualStart = new TimeOnly(9, 0);
		form.UsualEnd = new TimeOnly(17, 30);
		form.CommuteMinutes = 30;
	}

	/// <summary>
	/// Answers a form as the server would after saving it.
	/// </summary>
	/// <param name="form">A complete form.</param>
	/// <returns>The saved profile.</returns>
	private static SleepProfileView Saved(SleepForm form) => new(
		1,
		new SleepSettings(
			form.Days.Select(form.HoursOf).ToList(), form.CommuteMode, 30, form.ArrivalBufferMinutes, form.VariabilityBufferMinutes, form.SleepNeedMinutes,
			form.SleepOnsetMinutes, form.WindDownMinutes, form.GetUpMinutes, form.MorningBufferMinutes, null, null, null));

	/// <summary>
	/// Creates a planned day.
	/// </summary>
	/// <param name="date">The day.</param>
	/// <param name="hasAlarm">Whether an alarm rings at six that morning.</param>
	/// <returns>The day without tasks or conflicts.</returns>
	private static DayPlan Morning(DateOnly date, bool hasAlarm) => new(
		date, hasAlarm ? new TimeOnly(6, 0) : null, hasAlarm ? new DateTimeOffset(date, new TimeOnly(6, 0), TimeSpan.Zero) : null,
		ClockChange.None, null, null, null, null, 0, 0, 0, [], [], [], []);
	#endregion
}
