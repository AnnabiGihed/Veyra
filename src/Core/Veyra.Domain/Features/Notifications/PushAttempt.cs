namespace Veyra.Domain.Features.Notifications;

using System.Security.Cryptography;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Records that one event was hinted to one device, without any content. Its identifier follows from both, so
///               that a repeated delivery of the event is recognised.
/// </summary>
public sealed class PushAttempt
{
	#region Constants
	/// <summary>
	/// The bytes of an identifier.
	/// </summary>
	private const int IdentifierBytes = 16;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the identifier, derived from the event and the device.
	/// </summary>
	public Guid Id { get; private set; }

	/// <summary>
	/// Gets the device.
	/// </summary>
	public PushDeviceId DeviceId { get; private set; } = null!; // Set by the factory and by EF Core before any read.

	/// <summary>
	/// Gets what became of the hint.
	/// </summary>
	public PushOutcome Outcome { get; private set; }

	/// <summary>
	/// Gets the instant of the attempt.
	/// </summary>
	public DateTimeOffset AtUtc { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="PushAttempt"/> class for persistence.
	/// </summary>
	private PushAttempt()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="PushAttempt"/> class.
	/// </summary>
	/// <param name="id">The attempt identifier, derived from the device and the event.</param>
	/// <param name="deviceId">The device.</param>
	/// <param name="outcome">The outcome.</param>
	/// <param name="atUtc">The instant.</param>
	private PushAttempt(Guid id, PushDeviceId deviceId, PushOutcome outcome, DateTimeOffset atUtc)
	{
		Id = id;
		DeviceId = deviceId;
		Outcome = outcome;
		AtUtc = atUtc;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Records an attempt.
	/// </summary>
	/// <param name="eventId">The event that was hinted.</param>
	/// <param name="deviceId">The device.</param>
	/// <param name="outcome">The outcome.</param>
	/// <param name="now">The current time.</param>
	/// <returns>The record.</returns>
	public static PushAttempt Record(Guid eventId, PushDeviceId deviceId, PushOutcome outcome, DateTimeOffset now)
	{
		ArgumentNullException.ThrowIfNull(deviceId);
		return new PushAttempt(IdOf(eventId, deviceId), deviceId, outcome, now);
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Derives the identifier of the attempt of one event on one device.
	/// </summary>
	/// <param name="eventId">The event.</param>
	/// <param name="deviceId">The device.</param>
	/// <returns>The same identifier for the same pair.</returns>
	public static Guid IdOf(Guid eventId, PushDeviceId deviceId)
	{
		ArgumentNullException.ThrowIfNull(deviceId);
		Span<byte> source = stackalloc byte[IdentifierBytes + IdentifierBytes];
		eventId.TryWriteBytes(source);
		deviceId.Value.TryWriteBytes(source[IdentifierBytes..]);
		return new Guid(SHA256.HashData(source).AsSpan(0, IdentifierBytes));
	}
	#endregion
}
