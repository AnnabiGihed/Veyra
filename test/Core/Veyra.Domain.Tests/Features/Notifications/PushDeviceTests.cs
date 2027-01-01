namespace Veyra.Domain.Tests.Features.Notifications;

using Veyra.Domain.Features.Accounts;
using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Verifies push token limits.
/// </summary>
public sealed class PushDeviceTests
{
	#region Register Tests
	/// <summary>
	/// Verifies the length a token may have.
	/// </summary>
	/// <param name="length">The length.</param>
	/// <param name="isValid">True when accepted.</param>
	[Theory]
	[InlineData(0, false)]
	[InlineData(4096, true)]
	[InlineData(4097, false)]
	public void Register_TokenLength_IsLimited(int length, bool isValid)
	{
		var device = PushDevice.Register(AccountId.New(), Guid.CreateVersion7(), new string('t', length), DateTimeOffset.UnixEpoch);

		Assert.Equal(isValid, device.IsSuccess);
	}
	#endregion
}
