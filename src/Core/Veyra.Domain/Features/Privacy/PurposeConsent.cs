namespace Veyra.Domain.Features.Privacy;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records one consent with the version of the text that was accepted, so that it can be shown later what the
///               person agreed to.
/// </summary>
public sealed class PurposeConsent
{
	#region Properties
	/// <summary>
	/// Gets the identifier of the record; a person can give and withdraw consent for one purpose many times.
	/// </summary>
	public Guid Id { get; private set; }

	/// <summary>
	/// Gets the purpose.
	/// </summary>
	public ConsentPurpose Purpose { get; private set; }

	/// <summary>
	/// Gets the version of the accepted text.
	/// </summary>
	public string TextVersion { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the instant of acceptance.
	/// </summary>
	public DateTimeOffset GivenAtUtc { get; private set; }

	/// <summary>
	/// Gets the instant of withdrawal, or <see langword="null"/> while the consent stands.
	/// </summary>
	public DateTimeOffset? WithdrawnAtUtc { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the consent stands.
	/// </summary>
	public bool IsActive => WithdrawnAtUtc is null;

	/// <summary>
	/// Gets a value indicating whether the consent stands for an earlier text. It still counts, but the person must be asked
	/// to read the current text.
	/// </summary>
	public bool IsForEarlierText => IsActive && !string.Equals(TextVersion, PrivacySettings.CurrentTextVersion, StringComparison.Ordinal);
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="PurposeConsent"/> class for the persistence layer.
	/// </summary>
	private PurposeConsent()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="PurposeConsent"/> class.
	/// </summary>
	/// <param name="purpose">The purpose.</param>
	/// <param name="textVersion">The version of the accepted text.</param>
	/// <param name="now">The moment of acceptance.</param>
	internal PurposeConsent(ConsentPurpose purpose, string textVersion, DateTimeOffset now)
	{
		Id = Guid.CreateVersion7();
		Purpose = purpose;
		TextVersion = textVersion;
		GivenAtUtc = now;
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Ends the consent.
	/// </summary>
	/// <param name="now">The moment of withdrawal.</param>
	internal void Withdraw(DateTimeOffset now) => WithdrawnAtUtc = now;
	#endregion
}
