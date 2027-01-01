namespace Veyra.Domain.Tests.Features.Notifications;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies the limits of the reminder choices.
/// </summary>
public sealed class NotificationSettingsTests
{
	#region Update Tests
	/// <summary>
	/// Verifies the daily budget limits.
	/// </summary>
	/// <param name="budget">The budget.</param>
	/// <param name="isValid">True when accepted.</param>
	[Theory]
	[InlineData(-1, false)]
	[InlineData(0, true)]
	[InlineData(20, true)]
	[InlineData(21, false)]
	public void Update_Budget_IsLimited(int budget, bool isValid)
	{
		var settings = NotificationSettings.Create(AccountId.New());

		var updated = settings.Update(NotificationSettingsDetails.Default with { DailyBudget = budget }, 0);

		Assert.Equal(isValid, updated.IsSuccess);
	}

	/// <summary>
	/// Verifies that quiet hours need both ends and a kind may be named once.
	/// </summary>
	[Fact]
	public void Update_IncompleteChoices_AreRefused()
	{
		var settings = NotificationSettings.Create(AccountId.New());
		var twice = new CategoryPreference(ReminderCategory.Meal, true, false);

		var halfQuiet = settings.Update(NotificationSettingsDetails.Default with { QuietTo = null }, 0);
		var repeated = settings.Update(NotificationSettingsDetails.Default with { Categories = [twice, twice] }, 0);

		Assert.Equal(NotificationErrors.SettingsInvalid, halfQuiet.Error);
		Assert.Equal(NotificationErrors.SettingsInvalid, repeated.Error);
	}

	/// <summary>
	/// Verifies that a change made on an old version is refused.
	/// </summary>
	[Fact]
	public void Update_OldVersion_Conflicts()
	{
		var settings = NotificationSettings.Create(AccountId.New());
		settings.Update(NotificationSettingsDetails.Default, 0);

		var second = settings.Update(NotificationSettingsDetails.Default, 0);

		Assert.Equal(NotificationErrors.VersionMismatch, second.Error);
	}
	#endregion
}
