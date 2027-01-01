namespace Veyra.Application.Features.Notifications;

using Veyra.Domain.Features.Notifications;

/// <summary>
/// Author      : Gihed Annabi
/// Date        : 12-2026
/// Purpose     : Sends an opaque hint that tells a device to synchronize. A hint carries no content.
/// </summary>
public interface IPushSender
{
	#region Methods
	/// <summary>
	/// Sends one hint.
	/// </summary>
	/// <param name="token">The push token of the device.</param>
	/// <param name="cancellationToken">A token to cancel the operation.</param>
	/// <returns>What became of the hint; failures are returned, not thrown.</returns>
	Task<PushOutcome> SendSyncHintAsync(string token, CancellationToken cancellationToken);
	#endregion
}
