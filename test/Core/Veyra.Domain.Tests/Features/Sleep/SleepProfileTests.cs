namespace Veyra.Domain.Tests.Features.Sleep;

using Veyra.Domain.Features.Sleep;
using Veyra.Domain.Tests.Features.Scheduling;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the input limits of the sleep profile.
/// </summary>
public sealed class SleepProfileTests
{
	#region Update Tests
	/// <summary>
	/// Verifies that a valid update raises the version and keeps the week from Monday.
	/// </summary>
	[Fact]
	public void Update_ValidSettings_RaisesVersion()
	{
		var profile = SleepProfile.Create(PlanningExamples.Account);

		var result = profile.Update(PlanningExamples.Settings());

		Assert.True(result.IsSuccess);
		Assert.Equal(1, profile.Version);
		Assert.Equal(DayOfWeek.Monday, profile.ToSettings().Days[0].Day);
	}

	/// <summary>
	/// Verifies the limits of the sleep need.
	/// </summary>
	/// <param name="minutes">The sleep need.</param>
	/// <param name="isAccepted">Whether it is accepted.</param>
	[Theory]
	[InlineData(299, false)]
	[InlineData(300, true)]
	[InlineData(660, true)]
	[InlineData(661, false)]
	public void Update_SleepNeed_IsLimited(int minutes, bool isAccepted)
	{
		var result = SleepProfile.Create(PlanningExamples.Account).Update(PlanningExamples.Settings() with { SleepNeedMinutes = minutes });

		Assert.Equal(isAccepted, result.IsSuccess);
	}

	/// <summary>
	/// Verifies that work past midnight and missing days are refused.
	/// </summary>
	[Fact]
	public void Update_BadWeek_Fails()
	{
		var settings = PlanningExamples.Settings();
		var night = settings.Days.Select(day => day with { Location = WorkLocation.OnSite, Start = new TimeOnly(22, 0), End = new TimeOnly(6, 0) }).ToList();
		var profile = SleepProfile.Create(PlanningExamples.Account);

		Assert.Equal(SleepProfileErrors.WorkHoursInvalid, profile.Update(settings with { Days = night }).Error);
		Assert.Equal(SleepProfileErrors.DaysInvalid, profile.Update(settings with { Days = [.. settings.Days.Skip(1)] }).Error);
		Assert.Equal(0, profile.Version);
	}
	#endregion
}
