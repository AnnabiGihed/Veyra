namespace Veyra.Domain.Features.Accounts;

using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Owns one person's identity link, name, language, home time zone and signed-in devices. It enforces the refresh
///               token rules of ADR-0016, and every private record hangs off its identifier.
/// </summary>
public sealed class Account : LightweightAggregateRoot<AccountId>
{
	#region Constants
	/// <summary>
	/// The home zone of the Belgian release.
	/// </summary>
	public const string DefaultTimeZoneId = "Europe/Brussels";

	/// <summary>
	/// The most devices one account keeps signed in; the oldest ends when another one signs in.
	/// </summary>
	public const int MaximumDevices = 5;

	/// <summary>
	/// The longest name a person can give, in characters.
	/// </summary>
	public const int MaximumNameLength = 60;
	#endregion

	#region Static Instances
	/// <summary>
	/// The longest a device stays signed in without a new Google sign-in.
	/// </summary>
	public static readonly TimeSpan AbsoluteLifetime = TimeSpan.FromDays(90);

	/// <summary>
	/// The longest a device may stay unused before it must sign in again.
	/// </summary>
	public static readonly TimeSpan SlidingLifetime = TimeSpan.FromDays(30);

	/// <summary>
	/// The time a spent or revoked token is remembered, so that its reuse still ends the device session. An older one is refused without that effect.
	/// </summary>
	public static readonly TimeSpan SpentTokenMemory = TimeSpan.FromDays(7);
	#endregion

	#region Fields
	/// <summary>
	/// The refresh tokens behind <see cref="Sessions"/>.
	/// </summary>
	private readonly List<DeviceSession> sessions = [];
	#endregion

	#region Properties
	/// <summary>
	/// Gets the issuer of the external identity.
	/// </summary>
	public string Issuer { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the subject the issuer gave the person; with <see cref="Issuer"/> it identifies one account.
	/// </summary>
	public string Subject { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the name the person wants to be called by, or <see langword="null"/>. It is what the person typed, never taken
	/// from Google, and it identifies nobody.
	/// </summary>
	public string? Name { get; private set; }

	/// <summary>
	/// Gets the language of texts the server prepares for the person.
	/// </summary>
	public AppLanguage Language { get; private set; }

	/// <summary>
	/// Gets the IANA identifier of the home zone in which plans are made.
	/// </summary>
	public string TimeZoneId { get; private set; } = DefaultTimeZoneId;

	/// <summary>
	/// Gets the instant of the first sign-in.
	/// </summary>
	public DateTimeOffset CreatedAtUtc { get; private set; }

	/// <summary>
	/// Gets the refresh tokens of the account, including spent ones that reveal reuse.
	/// </summary>
	public IReadOnlyCollection<DeviceSession> Sessions => sessions.AsReadOnly();
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="Account"/> class for the persistence layer.
	/// </summary>
	private Account()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="Account"/> class.
	/// </summary>
	/// <param name="issuer">The issuer of the external identity.</param>
	/// <param name="subject">The subject of the external identity.</param>
	/// <param name="now">The moment of the first sign-in.</param>
	private Account(string issuer, string subject, DateTimeOffset now)
		: base(AccountId.New())
	{
		Issuer = issuer;
		Subject = subject;
		CreatedAtUtc = now;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Creates the account of a person who signs in for the first time.
	/// </summary>
	/// <param name="issuer">The verified issuer.</param>
	/// <param name="subject">The verified subject.</param>
	/// <param name="now">The moment of the sign-in.</param>
	/// <returns>An account without sessions, in English and in the Belgian home zone.</returns>
	/// <exception cref="ArgumentException">The issuer or the subject is empty.</exception>
	public static Account Create(string issuer, string subject, DateTimeOffset now)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(issuer);
		ArgumentException.ThrowIfNullOrWhiteSpace(subject);
		return new Account(issuer, subject, now);
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Checks whether a device is still signed in: its family holds a token that is unused, not withdrawn and alive.
	/// </summary>
	/// <param name="familyId">The family of the device.</param>
	/// <param name="now">The moment to judge at.</param>
	/// <returns><see langword="true"/> while the device session stands.</returns>
	public bool IsSignedIn(Guid familyId, DateTimeOffset now) =>
		sessions.Exists(session => session.FamilyId == familyId && session.IsCurrent && session.IsAliveAt(now, SlidingLifetime));

	/// <summary>
	/// Signs in a device and ends the oldest one when the account is at <see cref="MaximumDevices"/>.
	/// </summary>
	/// <param name="tokenHash">The hash of the refresh token handed to the device.</param>
	/// <param name="kind">Whether the session is personal or staff.</param>
	/// <param name="now">The moment of the sign-in.</param>
	/// <returns>The new session.</returns>
	public DeviceSession StartSession(string tokenHash, SessionKind kind, DateTimeOffset now)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);
		var active = sessions.Where(session => session.IsCurrent && session.IsAliveAt(now, SlidingLifetime)).ToList();
		if (active.Count >= MaximumDevices)
		{
			RevokeFamily(active.OrderBy(session => session.ExpiresAtUtc).First().FamilyId);
		}

		return Issue(Guid.CreateVersion7(), tokenHash, kind, now, now + AbsoluteLifetime);
	}

	/// <summary>
	/// Exchanges a refresh token for its successor. A repeat of the last spent token of a personal session is accepted while
	/// its successor is unused; any other repeat ends the family, and the caller must save that.
	/// </summary>
	/// <param name="presentedHash">The hash of the presented token.</param>
	/// <param name="nextHash">The hash of the token handed out instead.</param>
	/// <param name="now">The moment of the exchange.</param>
	/// <returns>The new session, or an authentication failure with <see cref="AccountErrors.SessionRefused"/>.</returns>
	public Result<DeviceSession> Rotate(string presentedHash, string nextHash, DateTimeOffset now)
	{
		var presented = sessions.Find(session => string.Equals(session.TokenHash, presentedHash, StringComparison.Ordinal));
		if (presented is null || !presented.IsAliveAt(now, SlidingLifetime))
		{
			return Refuse();
		}

		if (!presented.IsCurrent && !IsRepeatOfLostAnswer(presented))
		{
			RevokeFamily(presented.FamilyId);
			return Refuse();
		}

		foreach (var unused in sessions.Where(session => session.FamilyId == presented.FamilyId && session.IsCurrent && session != presented))
		{
			unused.Revoke();
		}

		presented.MarkRotated(now);
		return Issue(presented.FamilyId, nextHash, presented.Kind, now, presented.ExpiresAtUtc);
	}

	/// <summary>
	/// Signs out one device. Signing out a device that is already gone changes nothing.
	/// </summary>
	/// <param name="familyId">The family of the device.</param>
	public void EndSession(Guid familyId) => RevokeFamily(familyId);

	/// <summary>
	/// Changes what the person is called.
	/// </summary>
	/// <param name="name">The name; spaces around it are dropped, and an empty one removes it.</param>
	/// <returns>Success, or a validation failure with <see cref="AccountErrors.NameInvalid"/>.</returns>
	/// <exception cref="ArgumentNullException">The name is missing.</exception>
	public Result ChangeName(string name)
	{
		ArgumentNullException.ThrowIfNull(name);
		var trimmed = name.Trim();
		if (trimmed.Length > MaximumNameLength || trimmed.Any(char.IsControl))
		{
			return Result.Failure(AccountErrors.NameInvalid);
		}

		Name = trimmed.Length == 0 ? null : trimmed;
		Version++;
		return Result.Success();
	}

	/// <summary>
	/// Changes the language and the home zone.
	/// </summary>
	/// <param name="language">The language of server texts.</param>
	/// <param name="timeZoneId">The IANA identifier of the home zone.</param>
	/// <returns>Success, or a validation failure with <see cref="AccountErrors.TimeZoneUnknown"/>.</returns>
	public Result ChangePreferences(AppLanguage language, string timeZoneId)
	{
		if (!TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var zone) || !zone.HasIanaId)
		{
			return Result.Failure(AccountErrors.TimeZoneUnknown);
		}

		Language = language;
		TimeZoneId = timeZoneId;
		Version++;
		return Result.Success();
	}
	#endregion

	#region Private Helpers
	/// <summary>
	/// Builds the one failure that every refused refresh shares.
	/// </summary>
	/// <returns>The authentication failure.</returns>
	private static Result<DeviceSession> Refuse() =>
		Result.Failure<DeviceSession>(AccountErrors.SessionRefused, ResultExceptionType.AuthenticationRequired);

	/// <summary>
	/// Checks whether a spent token may be presented again because the answer with its successor may have been lost.
	/// </summary>
	/// <param name="presented">The session of the spent token.</param>
	/// <returns><see langword="true"/> for the last spent token of a personal family that still holds an unused token.</returns>
	private bool IsRepeatOfLostAnswer(DeviceSession presented)
	{
		var family = sessions.Where(session => session.FamilyId == presented.FamilyId).ToList();
		return presented is { Kind: SessionKind.Personal, IsRevoked: false }
			&& family.Exists(session => session.IsCurrent)
			&& presented.RotatedAtUtc == family.Max(session => session.RotatedAtUtc);
	}

	/// <summary>
	/// Adds a session to a family.
	/// </summary>
	/// <param name="familyId">The family.</param>
	/// <param name="tokenHash">The hash of the refresh token.</param>
	/// <param name="kind">Whether the family is personal or staff.</param>
	/// <param name="now">The moment of issue.</param>
	/// <param name="expiresAtUtc">The instant the family ends.</param>
	/// <returns>The added session.</returns>
	private DeviceSession Issue(Guid familyId, string tokenHash, SessionKind kind, DateTimeOffset now, DateTimeOffset expiresAtUtc)
	{
		var session = new DeviceSession(familyId, tokenHash, kind, now, expiresAtUtc);
		sessions.RemoveAll(candidate => candidate.IsForgettableAt(now, SlidingLifetime, SpentTokenMemory));
		sessions.Add(session);
		Version++;
		return session;
	}

	/// <summary>
	/// Withdraws every token of a family.
	/// </summary>
	/// <param name="familyId">The family.</param>
	private void RevokeFamily(Guid familyId)
	{
		foreach (var session in sessions.Where(session => session.FamilyId == familyId))
		{
			session.Revoke();
		}

		Version++;
	}
	#endregion
}
