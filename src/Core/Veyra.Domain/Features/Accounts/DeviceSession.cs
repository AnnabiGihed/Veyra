namespace Veyra.Domain.Features.Accounts;

using Pivot.Framework.Domain.Primitives;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds one issued refresh token as a hash. Tokens that replace each other share a family, which is the
///               signed-in device. The owning account decides when a token rotates or ends.
/// </summary>
public sealed class DeviceSession : Entity<DeviceSessionId>
{
	#region Properties
	/// <summary>
	/// Gets the family that all tokens of one sign-in share.
	/// </summary>
	public Guid FamilyId { get; private set; }

	/// <summary>
	/// Gets the SHA-256 hash of the refresh token in lowercase hexadecimal.
	/// </summary>
	public string TokenHash { get; private set; } = string.Empty;

	/// <summary>
	/// Gets whether the family is a personal or a staff session.
	/// </summary>
	public SessionKind Kind { get; private set; }

	/// <summary>
	/// Gets the instant the token was issued, the start of its sliding lifetime.
	/// </summary>
	public DateTimeOffset IssuedAtUtc { get; private set; }

	/// <summary>
	/// Gets the instant after which the family ends, however often it was refreshed.
	/// </summary>
	public DateTimeOffset ExpiresAtUtc { get; private set; }

	/// <summary>
	/// Gets the instant the token was exchanged, or <see langword="null"/> while it is unused.
	/// </summary>
	public DateTimeOffset? RotatedAtUtc { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the token was withdrawn.
	/// </summary>
	public bool IsRevoked { get; private set; }

	/// <summary>
	/// Gets a value indicating whether the token is the current one of its family.
	/// </summary>
	public bool IsCurrent => !IsRevoked && RotatedAtUtc is null;
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="DeviceSession"/> class for the persistence layer.
	/// </summary>
	private DeviceSession()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="DeviceSession"/> class.
	/// </summary>
	/// <param name="familyId">The family of the device.</param>
	/// <param name="tokenHash">The hash of the refresh token.</param>
	/// <param name="kind">Whether the family is personal or staff.</param>
	/// <param name="issuedAtUtc">The instant of issue.</param>
	/// <param name="expiresAtUtc">The instant the family ends.</param>
	internal DeviceSession(Guid familyId, string tokenHash, SessionKind kind, DateTimeOffset issuedAtUtc, DateTimeOffset expiresAtUtc)
		: base(DeviceSessionId.New())
	{
		FamilyId = familyId;
		TokenHash = tokenHash;
		Kind = kind;
		IssuedAtUtc = issuedAtUtc;
		ExpiresAtUtc = expiresAtUtc;
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Checks whether the token may still be presented at a moment.
	/// </summary>
	/// <param name="now">The moment to judge at.</param>
	/// <param name="slidingLifetime">The longest time a token may stay unused.</param>
	/// <returns><see langword="true"/> when neither lifetime has passed.</returns>
	public bool IsAliveAt(DateTimeOffset now, TimeSpan slidingLifetime) => now < ExpiresAtUtc && now - IssuedAtUtc < slidingLifetime;

	/// <summary>
	/// Checks whether the token no longer needs to be stored: it expired, or it was spent or issued to a revoked session too long ago to matter.
	/// </summary>
	/// <param name="now">The current moment.</param>
	/// <param name="slidingLifetime">The time an unused token stays valid.</param>
	/// <param name="spentTokenMemory">The time a spent token is remembered.</param>
	/// <returns><see langword="true"/> when the token can be removed.</returns>
	internal bool IsForgettableAt(DateTimeOffset now, TimeSpan slidingLifetime, TimeSpan spentTokenMemory) =>
		!IsAliveAt(now, slidingLifetime) || (!IsCurrent && now - (RotatedAtUtc ?? IssuedAtUtc) > spentTokenMemory);

	/// <summary>
	/// Records that the token was exchanged for the next one.
	/// </summary>
	/// <param name="now">The moment of the exchange.</param>
	internal void MarkRotated(DateTimeOffset now) => RotatedAtUtc = now;

	/// <summary>
	/// Withdraws the token; withdrawing twice changes nothing.
	/// </summary>
	internal void Revoke() => IsRevoked = true;
	#endregion
}
