namespace Veyra.Domain.Features.Notifications;

using System.Security.Cryptography;
using System.Text;
using Pivot.Framework.Domain.Primitives;
using Pivot.Framework.Domain.Shared;
using Veyra.Domain.Features.Accounts;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Holds the push token of one signed-in device, so that a sync hint can reach it.
/// </summary>
public sealed class PushDevice : LightweightAggregateRoot<PushDeviceId>
{
	#region Constants
	/// <summary>
	/// The most characters of a push token.
	/// </summary>
	public const int MaximumTokenLength = 4096;

	/// <summary>
	/// The length of a SHA-256 hash in hexadecimal.
	/// </summary>
	public const int TokenHashLength = 64;
	#endregion

	#region Properties
	/// <summary>
	/// Gets the owner.
	/// </summary>
	public AccountId AccountId { get; private set; } = null!; // Set by the factory and by EF Core before any read.

	/// <summary>
	/// Gets the family of the device session that registered the token.
	/// </summary>
	public Guid SessionFamilyId { get; private set; }

	/// <summary>
	/// Gets the token of the push provider.
	/// </summary>
	public string Token { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the hash of the token, unique over all accounts; a token itself can be too long for a database index.
	/// </summary>
	public string TokenHash { get; private set; } = string.Empty;

	/// <summary>
	/// Gets the instant the token was last registered.
	/// </summary>
	public DateTimeOffset RegisteredAtUtc { get; private set; }
	#endregion

	#region Constructors
	/// <summary>
	/// Initializes a new instance of the <see cref="PushDevice"/> class for persistence.
	/// </summary>
	private PushDevice()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="PushDevice"/> class.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="sessionFamilyId">The device.</param>
	private PushDevice(AccountId accountId, Guid sessionFamilyId)
		: base(PushDeviceId.New())
	{
		AccountId = accountId;
		SessionFamilyId = sessionFamilyId;
	}
	#endregion

	#region Factory Methods
	/// <summary>
	/// Registers the token of a device.
	/// </summary>
	/// <param name="accountId">The owner.</param>
	/// <param name="sessionFamilyId">The device.</param>
	/// <param name="token">The token.</param>
	/// <param name="now">The current time.</param>
	/// <returns>The device, or <c>Notifications.PushToken.Invalid</c>.</returns>
	public static Result<PushDevice> Register(AccountId accountId, Guid sessionFamilyId, string token, DateTimeOffset now)
	{
		var device = new PushDevice(accountId, sessionFamilyId);
		var updated = device.Refresh(token, now);
		return updated.IsSuccess ? device : Result.Failure<PushDevice>(updated.Error, updated.ResultExceptionType);
	}
	#endregion

	#region Domain Behaviours
	/// <summary>
	/// Replaces the token.
	/// </summary>
	/// <param name="token">The token.</param>
	/// <param name="now">The current time.</param>
	/// <returns>Success, or <c>Notifications.PushToken.Invalid</c>.</returns>
	public Result Refresh(string token, DateTimeOffset now)
	{
		if (string.IsNullOrWhiteSpace(token) || token.Length > MaximumTokenLength)
		{
			return Result.Failure(NotificationErrors.TokenInvalid);
		}

		Token = token;
		TokenHash = HashOf(token);
		RegisteredAtUtc = now;
		Version++;
		return Result.Success();
	}
	#endregion

	#region Public Methods
	/// <summary>
	/// Gives the hash under which a token is unique.
	/// </summary>
	/// <param name="token">The token.</param>
	/// <returns>The SHA-256 hash in lowercase hexadecimal.</returns>
	public static string HashOf(string token)
	{
		ArgumentNullException.ThrowIfNull(token);
		return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
	}
	#endregion
}
