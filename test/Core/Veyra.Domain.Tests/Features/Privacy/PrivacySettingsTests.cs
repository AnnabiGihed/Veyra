namespace Veyra.Domain.Tests.Features.Privacy;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies how consents of one purpose follow each other.
/// </summary>
public sealed class PrivacySettingsTests
{
	#region Static Instances
	/// <summary>
	/// The moment of the first consent.
	/// </summary>
	private static readonly DateTimeOffset Start = new(2027, 1, 4, 8, 0, 0, TimeSpan.Zero);
	#endregion

	#region Consent Tests
	/// <summary>
	/// Verifies that repeating a standing consent records nothing new.
	/// </summary>
	[Fact]
	public void GiveConsent_SameTextTwice_KeepsOneRecord()
	{
		var settings = PrivacySettings.Create(AccountId.New());
		settings.GiveConsent(ConsentPurpose.HealthData, PrivacySettings.CurrentTextVersion, Start);

		var repeated = settings.GiveConsent(ConsentPurpose.HealthData, PrivacySettings.CurrentTextVersion, Start.AddDays(1));

		Assert.True(repeated.IsSuccess);
		Assert.Equal(Start, Assert.Single(settings.Consents).GivenAtUtc);
	}

	/// <summary>
	/// Verifies that another text version is refused and leaves the standing consent.
	/// </summary>
	[Fact]
	public void GiveConsent_OtherText_IsRefused()
	{
		var settings = PrivacySettings.Create(AccountId.New());
		settings.GiveConsent(ConsentPurpose.HealthData, PrivacySettings.CurrentTextVersion, Start);

		var other = settings.GiveConsent(ConsentPurpose.HealthData, "2025-01", Start.AddDays(1));

		Assert.Equal(PrivacyErrors.ConsentTextOutdated, other.Error);
		Assert.True(Assert.Single(settings.Consents).IsActive);
	}

	/// <summary>
	/// Verifies that consent after a withdrawal adds a new record and keeps the old one.
	/// </summary>
	[Fact]
	public void GiveConsent_AfterWithdrawal_AddsRecord()
	{
		var settings = PrivacySettings.Create(AccountId.New());
		settings.GiveConsent(ConsentPurpose.HealthData, PrivacySettings.CurrentTextVersion, Start);
		settings.WithdrawConsent(ConsentPurpose.HealthData, Start.AddDays(1));

		settings.GiveConsent(ConsentPurpose.HealthData, PrivacySettings.CurrentTextVersion, Start.AddDays(2));

		Assert.Equal(2, settings.Consents.Count);
		Assert.Single(settings.Consents, consent => consent.IsActive);
	}
	#endregion
}
