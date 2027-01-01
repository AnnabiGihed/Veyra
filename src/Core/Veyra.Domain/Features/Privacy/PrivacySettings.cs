namespace Veyra.Domain.Features.Privacy;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Owns the feature choices and consents of one account. A feature that processes sensitive data can be on only
///               while its consent stands, and withdrawing the consent switches it off.
/// </summary>
public sealed class PrivacySettings : LightweightAggregateRoot<AccountId>
{
	#region Constants
	/// <summary>
	/// The version of the consent texts the apps must show.
	/// </summary>
	public const string CurrentTextVersion = "2026-12";
	#endregion

	#region Fields
	/// <summary>
	/// The choices behind <see cref="Features"/>.
	/// </summary>
	private readonly List<FeatureChoice> features = [];

	/// <summary>
	/// The records behind <see cref="Consents"/>.
	/// </summary>
	private readonly List<PurposeConsent> consents = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the choices the person made; a feature without a choice is off.
	/// </summary>
	public IReadOnlyCollection<FeatureChoice> Features => features.AsReadOnly();

	/// <summary>
	/// Gets the consents the person gave, including withdrawn ones.
	/// </summary>
	public IReadOnlyCollection<PurposeConsent> Consents => consents.AsReadOnly();
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="PrivacySettings"/> class for the persistence layer.
	/// </summary>
	private PrivacySettings()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="PrivacySettings"/> class.
	/// </summary>
	/// <param name="accountId">The account the settings belong to.</param>
	private PrivacySettings(AccountId accountId)
		: base(accountId)
	{
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates the settings of a new account with every feature off and no consent.
	/// </summary>
	/// <param name="accountId">The account.</param>
	/// <returns>The settings.</returns>
	public static PrivacySettings Create(AccountId accountId) => new(accountId);

	/// <summary>
	/// Names the consent a feature needs before it may run.
	/// </summary>
	/// <param name="feature">The feature.</param>
	/// <returns>The purpose, or <see langword="null"/> when the feature processes no sensitive data.</returns>
	public static ConsentPurpose? RequiredConsent(VeyraFeature feature) => feature switch
	{
		VeyraFeature.HealthConnect => ConsentPurpose.HealthConnectImport,
		VeyraFeature.LocationReminders => ConsentPurpose.LocationReminders,
		VeyraFeature.Pantry or VeyraFeature.Shopping => null,
		_ => ConsentPurpose.HealthData,
	};
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Checks whether a feature may run now.
	/// </summary>
	/// <param name="feature">The feature.</param>
	/// <returns><see langword="true"/> when the feature is on and its consent stands.</returns>
	public bool IsActive(VeyraFeature feature) =>
		features.Exists(choice => choice.Feature == feature && choice.IsEnabled) && HasRequiredConsent(feature);

	/// <summary>
	/// Switches a feature on.
	/// </summary>
	/// <param name="feature">The feature.</param>
	/// <param name="now">The moment of the change.</param>
	/// <returns>Success, or a conflict with <see cref="PrivacyErrors.ConsentRequired"/>.</returns>
	public Result EnableFeature(VeyraFeature feature, DateTimeOffset now)
	{
		if (!HasRequiredConsent(feature))
		{
			return Result.Failure(PrivacyErrors.ConsentRequired, ResultExceptionType.Conflict);
		}

		ChoiceOf(feature).Enable(now);
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Switches a feature off. Its history stays until the person deletes it.
	/// </summary>
	/// <param name="feature">The feature.</param>
	/// <param name="now">The moment of the change.</param>
	public void DisableFeature(VeyraFeature feature, DateTimeOffset now)
	{
		var choice = ChoiceOf(feature);
		var wasOn = choice.IsEnabled;
		choice.Disable(now);
		if (wasOn)
		{
			// Raising an event counts the change.
			RaiseDomainEvent(new FeatureDisabledDomainEvent(Guid.CreateVersion7(), now.UtcDateTime, Id.Value, feature));
		}
		else
		{
			Version++;
		}
	}

	/// <summary>
	/// Records consent for a purpose. Repeating a standing consent for the same text changes nothing; consent to a newer text replaces the standing one.
	/// </summary>
	/// <param name="purpose">The purpose.</param>
	/// <param name="textVersion">The version of the text the person read.</param>
	/// <param name="now">The moment of acceptance.</param>
	/// <returns>Success, or a conflict with <see cref="PrivacyErrors.ConsentTextOutdated"/>.</returns>
	public Result GiveConsent(ConsentPurpose purpose, string textVersion, DateTimeOffset now)
	{
		if (!string.Equals(textVersion, CurrentTextVersion, StringComparison.Ordinal))
		{
			return Result.Failure(PrivacyErrors.ConsentTextOutdated, ResultExceptionType.Conflict);
		}

		var standing = consents.Find(consent => consent.Purpose == purpose && consent.IsActive);
		if (standing is not null && string.Equals(standing.TextVersion, textVersion, StringComparison.Ordinal))
		{
			return Result.Success();
		}

		standing?.Withdraw(now);

		consents.Add(new PurposeConsent(purpose, textVersion, now));
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Withdraws consent for a purpose and switches off every feature that depends on it.
	/// </summary>
	/// <param name="purpose">The purpose.</param>
	/// <param name="now">The moment of withdrawal.</param>
	public void WithdrawConsent(ConsentPurpose purpose, DateTimeOffset now)
	{
		var standing = consents.Where(consent => consent.Purpose == purpose && consent.IsActive).ToList();
		foreach (var consent in standing)
		{
			consent.Withdraw(now);
		}

		foreach (var choice in features.Where(choice => choice.IsEnabled && RequiredConsent(choice.Feature) == purpose))
		{
			choice.Disable(now);
		}

		if (standing.Count > 0)
		{
			// Raising an event counts the change.
			RaiseDomainEvent(new ConsentWithdrawnDomainEvent(Guid.CreateVersion7(), now.UtcDateTime, Id.Value, purpose));
		}
		else
		{
			Version++;
		}
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Checks whether consent for a purpose stands.
	/// </summary>
	/// <param name="purpose">The purpose.</param>
	/// <returns><see langword="true"/> when it does.</returns>
	private bool HasConsent(ConsentPurpose purpose) => consents.Exists(consent => consent.Purpose == purpose && consent.IsActive);

	/// <summary>
	/// Checks whether the consent a feature needs stands.
	/// </summary>
	/// <param name="feature">The feature.</param>
	/// <returns><see langword="true"/> when it stands or none is needed.</returns>
	private bool HasRequiredConsent(VeyraFeature feature) => RequiredConsent(feature) is not { } purpose || HasConsent(purpose);

	/// <summary>
	/// Finds the choice of a feature and adds one that is off when none was made.
	/// </summary>
	/// <param name="feature">The feature.</param>
	/// <returns>The choice.</returns>
	private FeatureChoice ChoiceOf(VeyraFeature feature)
	{
		var choice = features.Find(candidate => candidate.Feature == feature);
		if (choice is null)
		{
			choice = new FeatureChoice(feature);
			features.Add(choice);
		}

		return choice;
	}
	#endregion
}
